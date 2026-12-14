using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Permisos;

public sealed class CuadrillasConflictoPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Nombre_duplicado_devuelve_conflicto_sin_exponer_detalles_de_bd()
    {
        var nombre = $"Prueba {Guid.NewGuid():N}";
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var primera = await supervisor.PostAsJsonAsync("/api/v1/panel/cuadrillas", new { nombre, turno = "Mañana" });
        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);

        var segunda = await supervisor.PostAsJsonAsync("/api/v1/panel/cuadrillas", new { nombre, turno = "Tarde" });
        Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);
        var contenido = await segunda.Content.ReadAsStringAsync();
        Assert.Contains("cuadrilla", contenido);
        Assert.DoesNotContain("cuadrillas_unidad_id_nombre_unique", contenido);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM cuadrillas WHERE unidad_id = 1 AND nombre = $1", nombre));
    }
}
