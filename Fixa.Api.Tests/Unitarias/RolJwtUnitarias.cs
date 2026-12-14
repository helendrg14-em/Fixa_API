using System.Security.Claims;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Servicios.Auth;

namespace Fixa.Api.Tests.Unitarias;

public sealed class RolJwtUnitarias
{
    private static ClaimsPrincipal Principal(params string[] roles) =>
        new(new ClaimsIdentity(roles.Select(rol => new Claim(ClaimTypes.Role, rol)), "Bearer"));

    [Theory]
    [InlineData(Roles.Administrador)]
    [InlineData(Roles.Supervisor)]
    [InlineData(Roles.Tecnico)]
    public void Acepta_el_rol_actual_de_un_funcionario(string rol) =>
        Assert.True(ServicioAutenticacion.Instancia.RolVigente(Principal(rol), new Usuario { Activo = true, Rol = rol }));

    [Theory]
    [InlineData(Roles.Administrador)]
    [InlineData(Roles.Supervisor)]
    [InlineData("operador")]
    [InlineData("otro")]
    public void Rechaza_el_rol_desactualizado_o_no_reconocido(string rol) =>
        Assert.False(ServicioAutenticacion.Instancia.RolVigente(Principal(rol), new Usuario { Activo = true, Rol = Roles.Tecnico }));

    [Fact]
    public void Rechaza_rol_ausente_o_varios_roles()
    {
        var usuario = new Usuario { Activo = true, Rol = Roles.Supervisor };

        Assert.False(ServicioAutenticacion.Instancia.RolVigente(Principal(), usuario));
        Assert.False(ServicioAutenticacion.Instancia.RolVigente(Principal(Roles.Supervisor, Roles.Administrador), usuario));
    }
}
