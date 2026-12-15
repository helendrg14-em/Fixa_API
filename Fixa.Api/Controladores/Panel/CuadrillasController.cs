using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Cuadrillas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = $"{Roles.Supervisor},{Roles.Administrador}")]
[Route("api/v1/panel/cuadrillas")]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public sealed class CuadrillasController(GestorCuadrillas gestor) : ControllerBase
{
    private long UsuarioId => ServicioAutenticacion.Instancia.IdUsuario(User);
    private bool EsAdministrador => User.IsInRole(Roles.Administrador);

    [HttpGet]
    [EndpointSummary("Listar las cuadrillas")]
    [ProducesResponseType<List<CuadrillaSalida>>(StatusCodes.Status200OK)]
    public Task<List<CuadrillaSalida>> Listar(CancellationToken cancelacion) =>
        gestor.ListarAsync(UsuarioId, EsAdministrador, cancelacion);

    [HttpGet("{id:long}")]
    [EndpointSummary("Consultar una cuadrilla por ID")]
    [ProducesResponseType<CuadrillaSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<CuadrillaSalida> ObtenerPorId(long id, CancellationToken cancelacion) =>
        gestor.ObtenerAsync(id, UsuarioId, EsAdministrador, cancelacion);

    [HttpGet("{id:long}/tecnicos")]
    [EndpointSummary("Listar los técnicos de una cuadrilla")]
    [ProducesResponseType<List<TecnicoSalida>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<List<TecnicoSalida>> Tecnicos(long id, CancellationToken cancelacion) =>
        gestor.TecnicosAsync(id, UsuarioId, EsAdministrador, cancelacion);

    [HttpPost]
    [EndpointSummary("Crear una cuadrilla")]
    [ProducesResponseType<CuadrillaSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear(CuadrillaEntrada entrada, CancellationToken cancelacion)
    {
        var cuadrilla = await gestor.CrearAsync(entrada, UsuarioId, EsAdministrador, cancelacion);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cuadrilla.Id }, cuadrilla);
    }

    [HttpPut("{id:long}")]
    [EndpointSummary("Editar el nombre y el turno de una cuadrilla")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Editar(long id, CuadrillaEntrada entrada, CancellationToken cancelacion)
    {
        await gestor.EditarAsync(id, entrada, UsuarioId, EsAdministrador, cancelacion);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    [EndpointSummary("Eliminar una cuadrilla sin técnicos ni programaciones")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Eliminar(long id, CancellationToken cancelacion)
    {
        await gestor.EliminarAsync(id, UsuarioId, EsAdministrador, cancelacion);
        return NoContent();
    }
}
