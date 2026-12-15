using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Fixa.Api.Configuracion;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Fixa.Api.Tests.Unitarias;

[CollectionDefinition("configuracion-jwt", DisableParallelization = true)]
public sealed class ColeccionConfiguracionJwt;

[Collection("configuracion-jwt")]
public sealed class ConfiguracionAuthUnitarias
{
    private const string ClavePrueba = "clave-de-pruebas-fixa-solo-para-tests-0123456789";

    [Fact]
    public void Autenticacion_conserva_la_duracion_y_costos_originales()
    {
        using var servicios = Servicios();
        Assert.Equal(15, servicios.GetRequiredService<IOptions<JwtOptions>>().Value.DuracionMinutos);
        var seguridad = servicios.GetRequiredService<IOptions<SeguridadOptions>>().Value;
        Assert.Equal(12, seguridad.CostoBcrypt);
        Assert.Equal(10, seguridad.CostoClaveVecino);
    }

    [Theory]
    [InlineData("Jwt:DuracionMinutos", "0")]
    [InlineData("Jwt:DuracionMinutos", "16")]
    [InlineData("Seguridad:CostoBcrypt", "11")]
    [InlineData("Seguridad:CostoBcrypt", "15")]
    [InlineData("Seguridad:CostoClaveVecino", "9")]
    public void Opciones_inseguras_no_se_aceptan(string clave, string valor)
    {
        using var servicios = Servicios(new() { [clave] = valor });
        if (clave.StartsWith("Jwt:", StringComparison.Ordinal))
            Assert.Throws<OptionsValidationException>(() => servicios.GetRequiredService<IOptions<JwtOptions>>().Value);
        else
            Assert.Throws<OptionsValidationException>(() => servicios.GetRequiredService<IOptions<SeguridadOptions>>().Value);
    }

    [Fact]
    public void Costo_de_clave_ciudadana_se_aplica_al_hash_y_se_verifica()
    {
        var claves = new VerificadorClave(Options.Create(new SeguridadOptions { CostoClaveVecino = 11 }));
        var hash = claves.HashVecino("CLAVE1");

        Assert.Equal("11", hash.Split('$')[2]);
        Assert.True(claves.VerificarVecino("CLAVE1", hash));
        Assert.False(claves.VerificarVecino("OTRAAA", hash));
        Assert.False(claves.VerificarVecino("CLAVE1", null));
    }

    [Fact]
    public void Token_respeta_duracion_firma_hs256_y_expiracion()
    {
        var auth = ServicioAutenticacion.Instancia;
        var claves = new VerificadorClave(Options.Create(new SeguridadOptions()));
        var usuario = new Usuario { Id = 17, Rol = Roles.Supervisor, Activo = true, Nombres = "Prueba", Apellidos = "JWT" };
        try
        {
            auth.Configurar(ClavePrueba, new JwtOptions { DuracionMinutos = 7 }, claves);
            var inicio = DateTime.UtcNow;
            var (token, expira) = auth.CrearToken(usuario);
            var manejador = new JwtSecurityTokenHandler { MapInboundClaims = true };
            var principal = manejador.ValidateToken(token, auth.ParametrosValidacion(), out var validado);

            Assert.Equal(SecurityAlgorithms.HmacSha256, ((JwtSecurityToken)validado).Header.Alg);
            Assert.InRange(expira, inicio.AddMinutes(7), inicio.AddMinutes(7).AddSeconds(2));
            Assert.Equal(17L, auth.IdUsuario(principal));
            Assert.True(auth.RolVigente(principal, usuario));

            var expirado = new JwtSecurityToken(claims: [new Claim("sub", "17"), new Claim("role", Roles.Supervisor)],
                expires: DateTime.UtcNow.AddMinutes(-1),
                signingCredentials: new SigningCredentials(auth.Clave, SecurityAlgorithms.HmacSha256));
            Assert.Throws<SecurityTokenExpiredException>(() =>
                manejador.ValidateToken(manejador.WriteToken(expirado), auth.ParametrosValidacion(), out _));

            var ajeno = new JwtSecurityToken(claims: [new Claim("sub", "17")], expires: DateTime.UtcNow.AddMinutes(1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes("otra-clave-exclusiva-de-prueba-0123456789")), SecurityAlgorithms.HmacSha256));
            Assert.ThrowsAny<SecurityTokenException>(() =>
                manejador.ValidateToken(manejador.WriteToken(ajeno), auth.ParametrosValidacion(), out _));
        }
        finally
        {
            auth.Configurar(ClavePrueba, new JwtOptions(), claves);
        }
    }

    private static ServiceProvider Servicios(Dictionary<string, string?>? valores = null)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(valores ?? []).Build();
        var servicios = new ServiceCollection();
        JwtOptions.Registrar(servicios, config);
        SeguridadOptions.Registrar(servicios, config);
        return servicios.BuildServiceProvider();
    }
}
