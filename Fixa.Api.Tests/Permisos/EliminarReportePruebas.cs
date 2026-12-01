using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Tests.Infraestructura;
using Microsoft.Extensions.DependencyInjection;

namespace Fixa.Api.Tests.Permisos;

public sealed class EliminarReportePruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    private const string Motivo = "No es un problema de la ciudad.";

    private Task<long> IdAsync(string codigo) =>
        Entorno.EscalarAsync<long>("SELECT id FROM reportes WHERE codigo = $1", codigo);

    private async Task<HttpResponseMessage> EliminarAsync(HttpClient cliente, string codigo, string motivo = Motivo) =>
        await cliente.DeleteAsync($"/api/v1/panel/reportes/{await IdAsync(codigo)}?motivo={Uri.EscapeDataString(motivo)}");

    private static (double Latitud, double Longitud) PuntoPropio() =>
        (Latitud + Random.Shared.NextDouble() * 0.004, Longitud + Random.Shared.NextDouble() * 0.004);

    [Fact]
    public async Task Eliminar_el_unico_reporte_oculta_el_caso_borra_la_foto_y_deja_el_historial()
    {
        var reporte = await RegistrarReporteAsync();
        var id = await IdAsync(reporte.Codigo);
        var foto = await Entorno.EscalarAsync<string>("SELECT public_id FROM fotos_reporte WHERE reporte_id = $1", id);
        var admin = await ComoAsync(Usuarios.Administrador);

        var respuesta = await EliminarAsync(admin, reporte.Codigo);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/v1/panel/casos/{reporte.CasoId}")).StatusCode);
        Assert.Equal(0L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM fotos_reporte WHERE reporte_id = $1", id));
        Assert.Contains(foto, Entorno.Api.Services.GetRequiredService<IAlmacenFotos>() is FotosFalsas fotos ? fotos.Eliminadas : []);
        Assert.Equal(Motivo, await Entorno.EscalarAsync<string>(
            "SELECT motivo FROM eventos_historial WHERE caso_id = $1 AND tipo = 'eliminacion' AND usuario_id IS NOT NULL", reporte.CasoId));
        Assert.Equal("recibida", await EstadoAsync(reporte.CasoId));
    }

    [Fact]
    public async Task El_vecino_de_un_reporte_eliminado_recibe_una_explicacion()
    {
        var reporte = await RegistrarReporteAsync();
        await EliminarAsync(await ComoAsync(Usuarios.Administrador), reporte.Codigo);

        var seguimiento = await Anonimo().PostAsJsonAsync("/api/v1/publico/seguimiento", new { codigo = reporte.Codigo, clave = reporte.Clave });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, seguimiento.StatusCode);
        Assert.Contains("eliminado", await seguimiento.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Si_quedan_otros_reportes_el_caso_sigue_y_el_apoyo_pasa_a_principal()
    {
        var (latitud, longitud) = PuntoPropio();
        var reporte = await RegistrarReporteAsync(latitud: latitud, longitud: longitud);
        await Anonimo().PostAsJsonAsync($"/api/v1/publico/casos/{reporte.CasoId}/apoyos",
            new { latitud, longitud, claveIdempotencia = Guid.NewGuid().ToString("N") });
        var admin = await ComoAsync(Usuarios.Administrador);

        var respuesta = await EliminarAsync(admin, reporte.Codigo);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/v1/panel/casos/{reporte.CasoId}")).StatusCode);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>(
            "SELECT count(*) FROM reportes WHERE caso_id = $1 AND eliminado_en IS NULL AND NOT es_apoyo", reporte.CasoId));
    }

    [Fact]
    public async Task Un_reporte_eliminado_no_aparece_entre_los_cercanos()
    {
        var (latitud, longitud) = PuntoPropio();
        var reporte = await RegistrarReporteAsync(latitud: latitud, longitud: longitud);
        await EliminarAsync(await ComoAsync(Usuarios.Administrador), reporte.Codigo);

        var cercanos = await Anonimo().GetStringAsync(FormattableString.Invariant(
            $"/api/v1/publico/casos/cercanos?categoria=bache&latitud={latitud}&longitud={longitud}"));

        Assert.DoesNotContain($"\"casoId\":{reporte.CasoId},", cercanos);
    }

    [Fact]
    public async Task No_se_elimina_el_unico_reporte_de_un_caso_con_trabajo()
    {
        var reporte = await ReporteEnAsync(EstadoCaso.PendienteValidacion);

        var respuesta = await EliminarAsync(await ComoAsync(Usuarios.Administrador), reporte.Codigo);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE codigo = $1 AND eliminado_en IS NULL", reporte.Codigo));
    }

    [Fact]
    public async Task Solo_el_administrador_elimina_y_exige_motivo()
    {
        var reporte = await RegistrarReporteAsync();
        var admin = await ComoAsync(Usuarios.Administrador);

        Assert.Equal(HttpStatusCode.Forbidden, (await EliminarAsync(await ComoAsync(Usuarios.SupervisorVialidad), reporte.Codigo)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await EliminarAsync(await ComoAsync(Usuarios.TecnicoCuadrillaA), reporte.Codigo)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await EliminarAsync(admin, reporte.Codigo, motivo: "")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await EliminarAsync(admin, reporte.Codigo)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await EliminarAsync(admin, reporte.Codigo)).StatusCode);
    }
}
