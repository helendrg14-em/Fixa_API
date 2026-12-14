using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Net.Http.Headers;
using Fixa.Api.Modelos;
using Fixa.Api.Tests.Infraestructura;
using Microsoft.IdentityModel.Tokens;

namespace Fixa.Api.Tests.Permisos;

public sealed class IdentidadJwtPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    private const string Ruta = "/api/v1/panel/auth/yo";

    private HttpClient ConToken(string? id, string? rol = Roles.Supervisor, DateTime? expira = null,
        params Claim[] extras)
    {
        var claims = new List<Claim> { new("unique_name", "Funcionario de prueba") };
        if (rol is not null)
            claims.Add(new Claim("role", rol));
        if (id is not null)
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, id));
        claims.AddRange(extras);
        var token = new JwtSecurityToken(claims: claims, expires: expira ?? DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(FabricaApi.ClaveJwtPruebas)), SecurityAlgorithms.HmacSha256));
        var cliente = Anonimo();
        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return cliente;
    }

    private Task<long> IdAsync(string correo) =>
        Entorno.EscalarAsync<long>("SELECT id FROM usuarios WHERE correo = $1", correo);

    [Fact]
    public async Task Un_token_del_login_identifica_la_cuenta()
    {
        using var cliente = await ComoAsync(Usuarios.SupervisorVialidad);
        var respuesta = await cliente.GetAsync(Ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(await IdAsync(Usuarios.SupervisorVialidad),
            (await respuesta.Content.ReadFromJsonAsync<Fixa.Api.Dtos.UsuarioActual>())!.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("texto")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("9223372036854775808")]
    [InlineData("9223372036854775807")]
    public async Task Token_firmado_con_identidad_invalida_o_inexistente_devuelve_401(string? id)
    {
        using var cliente = ConToken(id);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }

    [Fact]
    public async Task Token_firmado_de_cuenta_inactiva_devuelve_401()
    {
        var id = await Entorno.CrearUsuarioAsync($"jwt.inactivo.{Guid.NewGuid():N}@pruebas.fixa",
            Roles.Supervisor, unidad: 1, cuadrilla: null, activo: false);
        using var cliente = ConToken(id.ToString(CultureInfo.InvariantCulture));

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }

    [Theory]
    [InlineData(Usuarios.Administrador, Roles.Administrador)]
    [InlineData(Usuarios.SupervisorVialidad, Roles.Supervisor)]
    [InlineData(Usuarios.TecnicoCuadrillaA, Roles.Tecnico)]
    public async Task Token_con_claims_del_panel_y_rol_vigente_funciona(string correo, string rol)
    {
        using var cliente = ConToken((await IdAsync(correo)).ToString(CultureInfo.InvariantCulture), rol);
        var respuesta = await cliente.GetAsync(Ruta);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(rol, (await respuesta.Content.ReadFromJsonAsync<Fixa.Api.Dtos.UsuarioActual>())!.Rol);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("desconocido")]
    [InlineData(Roles.Administrador)]
    [InlineData(Roles.Tecnico)]
    public async Task Token_con_rol_ausente_inexistente_o_distinto_de_la_cuenta_devuelve_401(string? rol)
    {
        using var cliente = ConToken((await IdAsync(Usuarios.SupervisorVialidad)).ToString(CultureInfo.InvariantCulture), rol);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }

    [Fact]
    public async Task Administrador_que_pasa_a_tecnico_no_conserva_privilegios_del_token_anterior()
    {
        var correo = $"rol.cambiado.{Guid.NewGuid():N}@pruebas.fixa";
        var id = await Entorno.CrearUsuarioAsync(correo, Roles.Administrador, unidad: null, cuadrilla: null);
        using var anterior = await ComoAsync(correo);
        Assert.Equal(HttpStatusCode.OK, (await anterior.GetAsync("/api/v1/panel/casos")).StatusCode);

        await Entorno.EjecutarAsync("UPDATE usuarios SET rol = 'tecnico', unidad_id = 1, cuadrilla_id = 1 WHERE id = $1", id);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anterior.GetAsync("/api/v1/panel/casos")).StatusCode);
        using var nuevo = ConToken(id.ToString(CultureInfo.InvariantCulture), Roles.Tecnico);
        Assert.Equal(HttpStatusCode.OK, (await nuevo.GetAsync("/api/v1/panel/ordenes")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await nuevo.GetAsync("/api/v1/panel/casos")).StatusCode);
    }

    [Fact]
    public async Task Un_token_con_roles_ambiguos_se_rechaza()
    {
        using var cliente = ConToken((await IdAsync(Usuarios.SupervisorVialidad)).ToString(CultureInfo.InvariantCulture),
            Roles.Supervisor, null, new Claim("role", Roles.Administrador));

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }

    [Fact]
    public async Task Supervisor_reasignado_solo_consulta_su_unidad_vigente()
    {
        var correo = $"unidad.cambiada.{Guid.NewGuid():N}@pruebas.fixa";
        var id = await Entorno.CrearUsuarioAsync(correo, Roles.Supervisor, unidad: 1, cuadrilla: null);
        using var cliente = await ComoAsync(correo);
        var vialidad = await RegistrarReporteAsync("bache");
        var alumbrado = await RegistrarReporteAsync("alumbrado");

        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/v1/panel/casos/{vialidad.CasoId}")).StatusCode);
        await Entorno.EjecutarAsync("UPDATE usuarios SET unidad_id = 2 WHERE id = $1", id);

        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/v1/panel/casos/{vialidad.CasoId}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/api/v1/panel/casos/{alumbrado.CasoId}")).StatusCode);
    }

    [Fact]
    public async Task Token_expirado_de_cuenta_valida_devuelve_401()
    {
        using var cliente = ConToken((await IdAsync(Usuarios.SupervisorVialidad)).ToString(CultureInfo.InvariantCulture),
            expira: DateTime.UtcNow.AddMinutes(-1));

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }
}
