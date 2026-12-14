using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Publico;

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico/categorias")]
public class CategoriasPublicoController(FixaDbContext db) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Listar las categorías activas")]
    [ProducesResponseType<List<CategoriaSalida>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoriaSalida>>> Listar() =>
        await db.Categorias.AsNoTracking()
            .Where(c => c.Activa)
            .OrderBy(c => c.Id)
            .Select(c => new CategoriaSalida(c.Codigo, c.Nombre, c.Descripcion))
            .ToListAsync();

    [HttpGet("{codigo}/tipos")]
    [EndpointSummary("Listar los tipos de incidencia de una categoría")]
    [EndpointDescription("El parámetro de ruta codigo identifica la categoría.")]
    [ProducesResponseType<List<TipoIncidenciaSalida>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<List<TipoIncidenciaSalida>> Tipos(string codigo)
    {
        if (!ValoresBd.TryDesdeBd<CodigoCategoria>(codigo, out var categoria))
            throw new NoEncontradoException("La categoría no existe.");

        return CreadorCategoria.Para(categoria).Tipos()
            .Select(t => new TipoIncidenciaSalida(t.Key, t.Value))
            .ToList();
    }
}
