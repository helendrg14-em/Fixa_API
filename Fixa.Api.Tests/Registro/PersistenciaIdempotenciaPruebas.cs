using Fixa.Api.Dtos;
using Fixa.Api.Servicios.Fotos;
using Microsoft.Extensions.DependencyInjection;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Registro;

public sealed class PersistenciaIdempotenciaPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Reporte_persiste_relaciones_ubicacion_foto_evento_y_clave_solo_como_hash()
    {
        var reporte = await RegistrarReporteAsync();
        var relacionados = await Entorno.EscalarAsync<long>(
            """
            SELECT count(*) FROM reportes r
            JOIN casos c ON c.id = r.caso_id
            JOIN categorias cat ON cat.id = c.categoria_id
            JOIN unidades_responsables u ON u.id = c.unidad_id
            JOIN distritos d ON d.id = r.distrito_id
            JOIN fotos_reporte f ON f.reporte_id = r.id
            JOIN eventos_historial e ON e.caso_id = c.id
            WHERE r.codigo = $1 AND r.clave_hash <> $2 AND cat.codigo = 'bache'
              AND u.id = cat.unidad_id AND e.tipo = 'registro'
              AND ST_SRID(r.ubicacion) = 4326 AND ST_Contains(d.limite, r.ubicacion)
              AND ST_X(r.ubicacion) = $3 AND ST_Y(r.ubicacion) = $4
              AND f.url LIKE 'https://%'
            """, reporte.Codigo, reporte.Clave, Longitud, Latitud);

        Assert.Equal(1L, relacionados);
        var hash = await Entorno.EscalarAsync<string>("SELECT clave_hash FROM reportes WHERE codigo = $1", reporte.Codigo);
        Assert.True(BCrypt.Net.BCrypt.Verify(reporte.Clave, hash!));
    }

    [Fact]
    public async Task Reenvios_concurrentes_del_reporte_no_duplican_caso_foto_o_historial()
    {
        var datos = FormularioValido();
        using var clienteA = Anonimo();
        using var clienteB = Anonimo();
        var almacen = (FotosFalsas)Entorno.Api.Services.GetRequiredService<IAlmacenFotos>();
        var guardadasAntes = almacen.Guardadas.Select(f => f.PublicId).ToHashSet();
        var ambas = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var llegadas = 0;
        almacen.AntesDeGuardar = async cancelacion =>
        {
            if (Interlocked.Increment(ref llegadas) == 2)
                ambas.TrySetResult(true);
            await ambas.Task.WaitAsync(TimeSpan.FromSeconds(15), cancelacion);
        };

        HttpResponseMessage[] respuestas;
        try
        {
            respuestas = await Task.WhenAll(
                clienteA.PostAsync("/api/v1/publico/reportes", Multipart(datos, FotoJpg)),
                clienteB.PostAsync("/api/v1/publico/reportes", Multipart(datos, FotoJpg)));
        }
        finally
        {
            almacen.AntesDeGuardar = null;
        }

        if (respuestas.Count(r => r.StatusCode == HttpStatusCode.Created) != 1 ||
            respuestas.Count(r => r.StatusCode == HttpStatusCode.OK) != 1)
        {
            var detalles = await Task.WhenAll(respuestas.Select(DescribirRespuestaAsync));
            Assert.Fail($"Se esperaba un HTTP 201 y un HTTP 200: {string.Join(" | ", detalles)}");
        }

        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.OK);
        var a = (await respuestas[0].Content.ReadFromJsonAsync<ReporteRegistradoSalida>())!;
        var b = (await respuestas[1].Content.ReadFromJsonAsync<ReporteRegistradoSalida>())!;
        Assert.Equal(a.Codigo, b.Codigo);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE clave_idempotencia = $1", datos["claveIdempotencia"]));
        var casoId = await Entorno.EscalarAsync<long>("SELECT caso_id FROM reportes WHERE codigo = $1", a.Codigo);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM casos WHERE id = $1", casoId));
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM fotos_reporte f JOIN reportes r ON r.id = f.reporte_id WHERE r.codigo = $1", a.Codigo));
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1 AND tipo = 'registro'", casoId));
        var fotosNuevas = almacen.Guardadas.Where(f => !guardadasAntes.Contains(f.PublicId)).ToArray();
        Assert.Equal(2, fotosNuevas.Length);
        var persistida = await Entorno.EscalarAsync<string>(
            "SELECT f.public_id FROM fotos_reporte f JOIN reportes r ON r.id = f.reporte_id WHERE r.codigo = $1", a.Codigo);
        Assert.DoesNotContain(persistida!, almacen.Eliminadas);
        Assert.All(fotosNuevas.Where(f => f.PublicId != persistida), f => Assert.Contains(f.PublicId, almacen.Eliminadas));

        var vigente = await Entorno.EscalarAsync<string>("SELECT clave_hash FROM reportes WHERE codigo = $1", a.Codigo);
        Assert.True(BCrypt.Net.BCrypt.Verify(a.Clave!, vigente!) || BCrypt.Net.BCrypt.Verify(b.Clave!, vigente!));
        var reintento = await clienteA.PostAsync("/api/v1/publico/reportes", Multipart(datos, FotoJpg));
        Assert.Equal(HttpStatusCode.OK, reintento.StatusCode);
        var credenciales = (await reintento.Content.ReadFromJsonAsync<ReporteRegistradoSalida>())!;
        Assert.Equal(a.Codigo, credenciales.Codigo);
        Assert.Equal(HttpStatusCode.OK, (await clienteA.PostAsJsonAsync("/api/v1/publico/seguimiento",
            new { codigo = credenciales.Codigo, clave = credenciales.Clave })).StatusCode);
    }

    [Fact]
    public async Task Apoyos_concurrentes_con_la_misma_clave_se_registran_una_vez()
    {
        var reporte = await RegistrarReporteAsync();
        var datos = new { latitud = Latitud, longitud = Longitud, claveIdempotencia = Guid.NewGuid().ToString("N") };
        using var clienteA = Anonimo();
        using var clienteB = Anonimo();
        var ruta = $"/api/v1/publico/casos/{reporte.CasoId}/apoyos";

        var respuestas = await Task.WhenAll(clienteA.PostAsJsonAsync(ruta, datos), clienteB.PostAsJsonAsync(ruta, datos));

        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(respuestas, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE caso_id = $1 AND es_apoyo", reporte.CasoId));
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1 AND tipo = 'apoyo'", reporte.CasoId));
    }

    [Fact]
    public async Task Reporte_rechazado_no_deja_casos_reportes_fotos_ni_eventos_parciales()
    {
        var datos = FormularioValido();
        var casos = await Entorno.EscalarAsync<long>("SELECT count(*) FROM casos");
        var fotos = await Entorno.EscalarAsync<long>("SELECT count(*) FROM fotos_reporte");
        var eventos = await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE tipo = 'registro'");

        var respuesta = await EnviarReporteAsync(datos, "archivo no válido"u8.ToArray());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
        Assert.Equal(0L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE clave_idempotencia = $1", datos["claveIdempotencia"]));
        Assert.Equal(casos, await Entorno.EscalarAsync<long>("SELECT count(*) FROM casos"));
        Assert.Equal(fotos, await Entorno.EscalarAsync<long>("SELECT count(*) FROM fotos_reporte"));
        Assert.Equal(eventos, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE tipo = 'registro'"));
    }
}
