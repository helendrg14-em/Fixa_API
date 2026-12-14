using Fixa.Api.Modelos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Cierre;

public sealed class DecisionesExplicitasPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Validacion_sin_decision_no_cambia_estado_ni_historial(bool incluirNull)
    {
        var caso = await CasoEnAsync(EstadoCaso.PendienteValidacion);
        var intervencion = await IntervencionPendienteAsync(caso);
        var antes = await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var datos = new Dictionary<string, object?> { ["observacion"] = "Observación de prueba." };
        if (incluirNull)
            datos["aprobar"] = null;

        var respuesta = await supervisor.PostAsJsonAsync($"/api/v1/panel/casos/intervenciones/{intervencion}/validacion", datos);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("pendiente_validacion", await EstadoAsync(caso));
        Assert.Equal("pendiente", await Entorno.EscalarAsync<string>("SELECT estado_validacion FROM intervenciones WHERE id = $1", intervencion));
        Assert.Equal(antes, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", caso));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Resolver_revision_sin_decision_no_cambia_estado_ni_historial(bool incluirNull)
    {
        var reporte = await ReporteEnAsync(EstadoCaso.PendienteValidacion);
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var validacion = await supervisor.PostAsJsonAsync(
            $"/api/v1/panel/casos/intervenciones/{await IntervencionPendienteAsync(reporte.CasoId)}/validacion", new { aprobar = true });
        Assert.Equal(HttpStatusCode.NoContent, validacion.StatusCode);
        var peticion = await Anonimo().PostAsJsonAsync("/api/v1/publico/revisiones",
            new { codigo = reporte.Codigo, clave = reporte.Clave, motivo = "El bache sigue sin resolverse." });
        Assert.Equal(HttpStatusCode.Created, peticion.StatusCode);
        var solicitud = await Entorno.EscalarAsync<long>(
            "SELECT s.id FROM solicitudes_revision s JOIN reportes r ON r.id = s.reporte_id WHERE r.codigo = $1", reporte.Codigo);
        var antes = await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", reporte.CasoId);
        var datos = new Dictionary<string, object?> { ["respuesta"] = "Una respuesta de prueba." };
        if (incluirNull)
            datos["aceptar"] = null;

        var respuesta = await supervisor.PostAsJsonAsync($"/api/v1/panel/casos/revisiones/{solicitud}", datos);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("cerrada", await EstadoAsync(reporte.CasoId));
        Assert.Equal("pendiente", await Entorno.EscalarAsync<string>("SELECT estado FROM solicitudes_revision WHERE id = $1", solicitud));
        Assert.Equal(antes, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1", reporte.CasoId));
    }
}
