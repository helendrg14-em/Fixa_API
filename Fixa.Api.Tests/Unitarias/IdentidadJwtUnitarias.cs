using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Servicios.Auth;

namespace Fixa.Api.Tests.Unitarias;

public sealed class IdentidadJwtUnitarias
{
    private readonly ServicioAutenticacion auth = ServicioAutenticacion.Instancia;

    private static ClaimsPrincipal Identidad(params Claim[] claims) => new(new ClaimsIdentity(claims, "Bearer"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("9223372036854775808")]
    [InlineData(" 1")]
    [InlineData("1.0")]
    public void Un_identificador_invalido_no_autentica(string? valor)
    {
        var principal = valor is null ? Identidad() : Identidad(new Claim(ClaimTypes.NameIdentifier, valor));

        Assert.False(auth.TryIdUsuario(principal, out _));
        Assert.Throws<IdentidadTokenInvalidaException>(() => auth.IdUsuario(principal));
    }

    [Theory]
    [InlineData(ClaimTypes.NameIdentifier)]
    [InlineData(JwtRegisteredClaimNames.Sub)]
    public void Una_identidad_positiva_se_lee_correctamente(string tipo)
    {
        var principal = Identidad(new Claim(tipo, "25"));

        Assert.True(auth.TryIdUsuario(principal, out var id));
        Assert.Equal(25L, id);
    }

    [Fact]
    public void Identificadores_ambiguos_se_rechazan()
    {
        var principal = Identidad(new Claim(ClaimTypes.NameIdentifier, "1"), new Claim(JwtRegisteredClaimNames.Sub, "2"));

        Assert.False(auth.TryIdUsuario(principal, out _));
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    public void Solo_entran_cuentas_habilitadas(bool activo, bool debeRegistrarPassword, bool esperado) =>
        Assert.Equal(esperado, auth.PuedeEntrar(new Usuario
        {
            Rol = Roles.Supervisor, Activo = activo, DebeRegistrarPassword = debeRegistrarPassword,
        }));
}
