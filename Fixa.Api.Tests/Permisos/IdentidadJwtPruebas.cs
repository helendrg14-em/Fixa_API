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

    private HttpClient ConToken(string? id, string rol = Roles.Supervisor, DateTime? expira = null,
        params Claim[] extras)
    {
        var claims = new List<Claim> { new("role", rol), new("unique_name", "Funcionario de prueba") };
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

    [Fact]
    public async Task Token_expirado_de_cuenta_valida_devuelve_401()
    {
        using var cliente = ConToken((await IdAsync(Usuarios.SupervisorVialidad)).ToString(CultureInfo.InvariantCulture),
            expira: DateTime.UtcNow.AddMinutes(-1));

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Ruta)).StatusCode);
    }
}
