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

    [Fact]
    public async Task Altas_simultaneas_del_mismo_nombre_crean_una_sola_cuadrilla()
    {
        var nombre = $"Concurrente {Guid.NewGuid():N}";
        using var primero = await ComoAsync(Usuarios.SupervisorVialidad);
        using var segundo = await ComoAsync(Usuarios.Administrador);

        var respuestas = await Task.WhenAll(
            primero.PostAsJsonAsync("/api/v1/panel/cuadrillas", new { nombre, turno = "Mañana" }),
            segundo.PostAsJsonAsync("/api/v1/panel/cuadrillas", new { nombre = $" {nombre} ", turno = "Tarde", unidadId = 1 }));

        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM cuadrillas WHERE unidad_id = 1 AND nombre = $1", nombre));
    }

    [Fact]
    public async Task Ediciones_simultaneas_no_dejan_dos_cuadrillas_con_el_mismo_nombre()
    {
        const string ruta = "/api/v1/panel/cuadrillas";
        var nombre = $"Editar {Guid.NewGuid():N}";
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        using var admin = await ComoAsync(Usuarios.Administrador);
        var a = await supervisor.PostAsJsonAsync(ruta, new { nombre = $"{nombre} A", turno = "Tarde" });
        var b = await supervisor.PostAsJsonAsync(ruta, new { nombre = $"{nombre} B", turno = "Tarde" });
        Assert.Equal(HttpStatusCode.Created, a.StatusCode);
        Assert.Equal(HttpStatusCode.Created, b.StatusCode);
        var idA = (await a.Content.ReadFromJsonAsync<Fixa.Api.Dtos.CuadrillaSalida>())!.Id;
        var idB = (await b.Content.ReadFromJsonAsync<Fixa.Api.Dtos.CuadrillaSalida>())!.Id;

        var respuestas = await Task.WhenAll(
            supervisor.PutAsJsonAsync($"{ruta}/{idA}", new { nombre, turno = "Tarde" }),
            admin.PutAsJsonAsync($"{ruta}/{idB}", new { nombre, turno = "Tarde" }));

        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.NoContent);
        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM cuadrillas WHERE unidad_id = 1 AND nombre = $1", nombre));
    }

    [Fact]
    public async Task Un_nombre_puede_repetirse_en_otra_unidad_y_se_conserva_la_distincion_de_mayusculas()
    {
        var nombre = $"Cuadrilla {Guid.NewGuid():N}";
        using var admin = await ComoAsync(Usuarios.Administrador);
        Assert.Equal(HttpStatusCode.Created, (await admin.PostAsJsonAsync("/api/v1/panel/cuadrillas",
            new { nombre, turno = "Tarde", unidadId = 1 })).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await admin.PostAsJsonAsync("/api/v1/panel/cuadrillas",
            new { nombre, turno = "Tarde", unidadId = 2 })).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await admin.PostAsJsonAsync("/api/v1/panel/cuadrillas",
            new { nombre = nombre.ToUpperInvariant(), turno = "Tarde", unidadId = 1 })).StatusCode);
    }
}
