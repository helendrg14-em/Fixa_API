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
    public async Task<ActionResult<List<CategoriaSalida>>> Listar(CancellationToken cancelacion) =>
        await CategoriasDisponibles.Activas(db)
            .OrderBy(c => c.Id)
            .Select(c => new CategoriaSalida(c.Codigo, c.Nombre, c.Descripcion))
            .ToListAsync(cancelacion);

    [HttpGet("{codigo}/tipos")]
    public async Task<ActionResult<List<TipoIncidenciaSalida>>> Tipos(string codigo, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<CodigoCategoria>(codigo, out var categoria)
            || !await CategoriasDisponibles.Activas(db).AnyAsync(c => c.Codigo == categoria.ABd(), cancelacion))
            throw new NoEncontradoException("La categoría no existe.");

        return CreadorCategoria.Para(categoria).Tipos()
            .Select(t => new TipoIncidenciaSalida(t.Key, t.Value))
            .ToList();
    }
}
