using Fixa.Api.Modelos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Permisos;

public sealed class TransicionesPermisosPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Transiciones_invalidas_no_escriben_estado_prioridad_programacion_ni_historial()
    {
        var caso = await CasoEnAsync(EstadoCaso.Recibida);
        var eventos = await EventosAsync(caso);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.PatchAsJsonAsync(
            $"/api/v1/panel/casos/{caso}/estado", new { estado = "cerrada" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.PatchAsJsonAsync(
            $"/api/v1/panel/casos/{caso}/estado", new { estado = "recibida, en_revision" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.PatchAsJsonAsync(
            $"/api/v1/panel/casos/{caso}/prioridad", new { prioridad = "alta", justificacion = "Motivo de prueba suficiente." })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await supervisor.PostAsJsonAsync(
            $"/api/v1/panel/casos/{caso}/programaciones", new { cuadrillaId = 1, fecha = HoraBolivia.Hoy() })).StatusCode);

        Assert.Equal("recibida", await EstadoAsync(caso));
        Assert.Null(await Entorno.EscalarAsync<string>("SELECT prioridad FROM casos WHERE id = $1", caso));
        Assert.Equal(0L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM programaciones WHERE caso_id = $1", caso));
        Assert.Equal(eventos, await EventosAsync(caso));
    }

    [Fact]
    public async Task Supervisor_y_tecnico_ajeno_no_inician_el_trabajo_de_una_cuadrilla()
    {
        var caso = await CasoEnAsync(EstadoCaso.Programada);
        var eventos = await EventosAsync(caso);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        using var ajeno = await ComoAsync(Usuarios.TecnicoCuadrillaB);

        Assert.Equal(HttpStatusCode.Forbidden, (await supervisor.PostAsync($"/api/v1/panel/ordenes/{caso}/inicio", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ajeno.PostAsync($"/api/v1/panel/ordenes/{caso}/inicio", null)).StatusCode);
        Assert.Equal("programada", await EstadoAsync(caso));
        Assert.Equal(eventos, await EventosAsync(caso));
    }

    [Fact]
    public async Task Tecnico_no_resuelve_una_revision_del_vecino()
    {
        var (reporte, solicitud) = await CerradoConRevisionAsync();
        var antes = await EventosAsync(reporte.CasoId);
        using var tecnico = await ComoAsync(Usuarios.TecnicoCuadrillaA);

        var respuesta = await tecnico.PostAsJsonAsync($"/api/v1/panel/casos/revisiones/{solicitud}", new { aceptar = true });
        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal("cerrada", await EstadoAsync(reporte.CasoId));
        Assert.Equal("pendiente", await Entorno.EscalarAsync<string>("SELECT estado FROM solicitudes_revision WHERE id = $1", solicitud));
        Assert.Equal(antes, await EventosAsync(reporte.CasoId));
    }

    [Fact]
    public async Task Se_conserva_el_permiso_actual_del_administrador_para_responder_revisiones()
    {
        var (reporte, solicitud) = await CerradoConRevisionAsync();
        var antes = await EventosAsync(reporte.CasoId);
        using var administrador = await ComoAsync(Usuarios.Administrador);

        var respuesta = await administrador.PostAsJsonAsync($"/api/v1/panel/casos/revisiones/{solicitud}",
            new { aceptar = false, respuesta = "Motivo de rechazo de prueba." });

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal("cerrada", await EstadoAsync(reporte.CasoId));
        Assert.Equal("rechazada", await Entorno.EscalarAsync<string>("SELECT estado FROM solicitudes_revision WHERE id = $1", solicitud));
        Assert.Equal(antes + 1, await EventosAsync(reporte.CasoId));
    }

    private Task<long> EventosAsync(long casoId) =>
        Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", casoId);

    private async Task<(ReporteCreado Reporte, long Solicitud)> CerradoConRevisionAsync()
    {
        var reporte = await ReporteEnAsync(EstadoCaso.PendienteValidacion);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var validar = await supervisor.PostAsJsonAsync(
            $"/api/v1/panel/casos/intervenciones/{await IntervencionPendienteAsync(reporte.CasoId)}/validacion", new { aprobar = true });
        Assert.Equal(HttpStatusCode.NoContent, validar.StatusCode);
        var pedir = await Anonimo().PostAsJsonAsync("/api/v1/publico/revisiones",
            new { codigo = reporte.Codigo, clave = reporte.Clave, motivo = "El reporte requiere otra revisión." });
        Assert.Equal(HttpStatusCode.Created, pedir.StatusCode);
        var solicitud = await Entorno.EscalarAsync<long>(
            "SELECT s.id FROM solicitudes_revision s JOIN reportes r ON r.id = s.reporte_id WHERE r.codigo = $1", reporte.Codigo);
        return (reporte, solicitud);
    }
}
