using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Registro;

public sealed class RegistroReportesPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Las_fechas_se_guardan_en_hora_de_Bolivia_aunque_el_servidor_este_en_UTC()
    {
        var antes = Fixa.Api.Modelos.HoraBolivia.Ahora().AddMinutes(-2);
        var reporte = await RegistrarReporteAsync();
        var despues = Fixa.Api.Modelos.HoraBolivia.Ahora().AddMinutes(2);

        var creacion = await Entorno.EscalarAsync<DateTime>("SELECT fecha_creacion FROM casos WHERE id = $1", reporte.CasoId);
        var evento = await Entorno.EscalarAsync<DateTime>("SELECT fecha_hora FROM eventos_historial WHERE caso_id = $1", reporte.CasoId);

        Assert.InRange(creacion, antes, despues);
        Assert.InRange(evento, antes, despues);
    }

    [Fact]
    public async Task Reporte_valido_crea_caso_recibido_con_codigo_y_evento()
    {
        var reporte = await RegistrarReporteAsync();

        Assert.Matches(@"^FX-\d{4}-\d{6}$", reporte.Codigo);
        Assert.Equal(6, reporte.Clave.Length);
        Assert.Equal("recibida", await EstadoAsync(reporte.CasoId));
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM eventos_historial WHERE caso_id = $1 AND tipo = 'registro'", reporte.CasoId));
    }

    [Fact]
    public async Task Reenviar_la_misma_solicitud_no_crea_otro_caso()
    {
        var formulario = FormularioValido();

        var primera = await EnviarReporteAsync(formulario, FotoJpg);
        var segunda = await EnviarReporteAsync(formulario, FotoJpg);

        await ExigirEstadoAsync(primera, HttpStatusCode.Created);
        await ExigirEstadoAsync(segunda, HttpStatusCode.OK);
        Assert.Equal(1L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE clave_idempotencia = $1", formulario["claveIdempotencia"]));
    }

    [Fact]
    public async Task El_reintento_entrega_una_clave_que_sirve_para_el_seguimiento()
    {
        var formulario = FormularioValido();
        await ExigirEstadoAsync(await EnviarReporteAsync(formulario, FotoJpg), HttpStatusCode.Created);

        var respuesta = await EnviarReporteAsync(formulario, FotoJpg);
        await ExigirEstadoAsync(respuesta, HttpStatusCode.OK);
        var reintento = (await respuesta.Content.ReadFromJsonAsync<Entregado>())!;

        var seguimiento = await Anonimo().PostAsJsonAsync("/api/v1/publico/seguimiento", new { codigo = reintento.Codigo, clave = reintento.Clave });
        await ExigirEstadoAsync(seguimiento, HttpStatusCode.OK);
    }

    [Fact]
    public async Task El_reintento_no_entrega_clave_si_paso_un_dia_o_la_idempotencia_es_corta()
    {
        var antiguo = FormularioValido();
        await ExigirEstadoAsync(await EnviarReporteAsync(antiguo, FotoJpg), HttpStatusCode.Created);
        await Entorno.EjecutarAsync("UPDATE reportes SET fecha_registro = fecha_registro - interval '2 days' WHERE clave_idempotencia = $1", antiguo["claveIdempotencia"]);
        var corto = FormularioValido();
        corto["claveIdempotencia"] = Guid.NewGuid().ToString("N")[..12];
        await ExigirEstadoAsync(await EnviarReporteAsync(corto, FotoJpg), HttpStatusCode.Created);

        foreach (var formulario in new[] { antiguo, corto })
        {
            var respuesta = await EnviarReporteAsync(formulario, FotoJpg);
            await ExigirEstadoAsync(respuesta, HttpStatusCode.OK);
            Assert.Null((await respuesta.Content.ReadFromJsonAsync<Entregado>())!.Clave);
        }
    }

    private sealed record Entregado(string Codigo, string? Clave);

    [Fact]
    public async Task Reporte_sin_foto_es_rechazado()
    {
        var respuesta = await EnviarReporteAsync(FormularioValido());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
    }

    [Fact]
    public async Task Archivo_que_no_es_imagen_es_rechazado_aunque_diga_jpg()
    {
        var respuesta = await EnviarReporteAsync(FormularioValido(), "no soy una foto"u8.ToArray());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
    }

    [Fact]
    public async Task Ubicacion_fuera_de_los_distritos_es_rechazada()
    {
        var formulario = FormularioValido();
        formulario["latitud"] = LatitudFuera.ToString(System.Globalization.CultureInfo.InvariantCulture);
        formulario["longitud"] = LongitudFuera.ToString(System.Globalization.CultureInfo.InvariantCulture);

        var respuesta = await EnviarReporteAsync(formulario, FotoJpg);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public async Task Coordenadas_no_finitas_no_crean_reportes_ni_generan_500(string valor)
    {
        var formulario = FormularioValido();
        formulario["latitud"] = valor;
        var respuesta = await EnviarReporteAsync(formulario, FotoJpg);

        Assert.True(respuesta.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(0L, await Entorno.EscalarAsync<long>("SELECT count(*) FROM reportes WHERE clave_idempotencia = $1", formulario["claveIdempotencia"]));
    }

    [Theory]
    [InlineData("drenaje")]
    [InlineData("seguridad")]
    public async Task Solo_se_aceptan_las_tres_categorias(string categoria)
    {
        var formulario = FormularioValido();
        formulario["categoria"] = categoria;

        var respuesta = await EnviarReporteAsync(formulario, FotoJpg);

        Assert.False(respuesta.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Seguimiento_con_codigo_y_clave_correctos_muestra_el_estado()
    {
        var reporte = await RegistrarReporteAsync();

        var respuesta = await Anonimo().PostAsJsonAsync("/api/v1/publico/seguimiento", new { codigo = reporte.Codigo, clave = reporte.Clave });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Contains(reporte.Codigo, await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Seguimiento_con_clave_incorrecta_o_codigo_inexistente_da_el_mismo_error()
    {
        var reporte = await RegistrarReporteAsync();

        var claveMala = await Anonimo().PostAsJsonAsync("/api/v1/publico/seguimiento", new { codigo = reporte.Codigo, clave = "ZZZZZZ" });
        var codigoMalo = await Anonimo().PostAsJsonAsync("/api/v1/publico/seguimiento", new { codigo = "FX-1999-000001", clave = reporte.Clave });

        Assert.Equal(HttpStatusCode.Unauthorized, claveMala.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, codigoMalo.StatusCode);
        Assert.Equal(await claveMala.Content.ReadFromJsonAsync<Problema>(), await codigoMalo.Content.ReadFromJsonAsync<Problema>());
    }

    [Fact]
    public async Task Registro_tiene_limite_de_peticiones_por_ip()
    {
        var cliente = Anonimo(ip: "10.200.0.1");
        HttpStatusCode ultimo = default;
        for (var i = 0; i < 11; i++)
            ultimo = (await cliente.PostAsync("/api/v1/publico/reportes", Multipart(FormularioValido(), FotoJpg))).StatusCode;

        Assert.Equal(HttpStatusCode.TooManyRequests, ultimo);
    }

    private sealed record Problema(string Title, int Status);
}
