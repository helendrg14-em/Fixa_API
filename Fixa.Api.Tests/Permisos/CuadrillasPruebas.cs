using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Permisos;

public sealed class CuadrillasPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    private const string Ruta = "/api/v1/panel/cuadrillas";
    private static string Nombre() => $"Cuadrilla {Guid.NewGuid():N}";

    [Fact]
    public async Task Supervisor_crea_edita_y_elimina_solo_en_su_unidad()
    {
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        using var ajeno = await ComoAsync(Usuarios.SupervisorAlumbrado);
        var nombre = Nombre();

        var alta = await supervisor.PostAsJsonAsync(Ruta, new { nombre, turno = " mañana ", unidadId = 2 });
        Assert.Equal(HttpStatusCode.Created, alta.StatusCode);
        var cuadrilla = (await alta.Content.ReadFromJsonAsync<CuadrillaSalida>())!;
        var ruta = $"{Ruta}/{cuadrilla.Id}";
        Assert.Equal(1L, cuadrilla.UnidadId);
        Assert.Equal("Mañana", cuadrilla.Turno);
        Assert.Equal(HttpStatusCode.OK, (await supervisor.GetAsync(ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ajeno.GetAsync(ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ajeno.GetAsync($"{ruta}/tecnicos")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ajeno.PutAsJsonAsync(ruta, new { nombre, turno = "Tarde" })).StatusCode);

        var editado = await supervisor.PutAsJsonAsync(ruta, new { nombre = $"{nombre} B", turno = "Tarde", unidadId = 2 });
        Assert.Equal(HttpStatusCode.NoContent, editado.StatusCode);
        var actual = await supervisor.GetFromJsonAsync<CuadrillaSalida>(ruta);
        Assert.Equal(1L, actual!.UnidadId);
        Assert.Equal("Tarde", actual.Turno);
        Assert.Equal($"{nombre} B", actual.Nombre);
        Assert.Equal(HttpStatusCode.NoContent, (await supervisor.DeleteAsync(ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await supervisor.GetAsync(ruta)).StatusCode);
    }

    [Fact]
    public async Task Administrador_indica_unidad_y_tecnico_no_gestiona_cuadrillas()
    {
        using var admin = await ComoAsync(Usuarios.Administrador);
        using var tecnico = await ComoAsync(Usuarios.TecnicoCuadrillaA);
        var nombre = Nombre();
        Assert.Equal(HttpStatusCode.UnprocessableEntity,
            (await admin.PostAsJsonAsync(Ruta, new { nombre, turno = "Tarde" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,
            (await admin.PostAsJsonAsync(Ruta, new { nombre, turno = "Noche", unidadId = 2 })).StatusCode);
        var alta = await admin.PostAsJsonAsync(Ruta, new { nombre, turno = "Tarde", unidadId = 2 });
        Assert.Equal(HttpStatusCode.Created, alta.StatusCode);
        var cuadrilla = (await alta.Content.ReadFromJsonAsync<CuadrillaSalida>())!;
        Assert.Equal(2L, cuadrilla.UnidadId);
        Assert.Equal(HttpStatusCode.Forbidden, (await tecnico.GetAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await tecnico.DeleteAsync($"{Ruta}/{cuadrilla.Id}")).StatusCode);
    }

    [Fact]
    public async Task No_se_elimina_una_cuadrilla_con_tecnicos_o_programaciones()
    {
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var tecnicos = await supervisor.GetFromJsonAsync<List<TecnicoSalida>>($"{Ruta}/1/tecnicos");
        Assert.Contains(tecnicos!, t => t.Correo == Usuarios.TecnicoCuadrillaA);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.DeleteAsync($"{Ruta}/1")).StatusCode);

        var alta = await supervisor.PostAsJsonAsync(Ruta, new { nombre = Nombre(), turno = "Tarde" });
        Assert.Equal(HttpStatusCode.Created, alta.StatusCode);
        var cuadrilla = (await alta.Content.ReadFromJsonAsync<CuadrillaSalida>())!;
        var caso = await CasoEnAsync(EstadoCaso.Asignada);
        var programacion = await supervisor.PostAsJsonAsync($"/api/v1/panel/casos/{caso}/programaciones",
            new { cuadrillaId = cuadrilla.Id, fecha = HoraBolivia.Hoy() });
        Assert.Equal(HttpStatusCode.NoContent, programacion.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.DeleteAsync($"{Ruta}/{cuadrilla.Id}")).StatusCode);
    }
}
