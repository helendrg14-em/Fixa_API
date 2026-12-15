using System.Text.Json;
using Fixa.Api.Dtos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Vecino;

public sealed class ConsultaCasosCercanosPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    private static string Ruta(double latitud, double longitud, string categoria = "bache") =>
        FormattableString.Invariant($"/api/v1/publico/casos/cercanos?categoria={categoria}&latitud={latitud}&longitud={longitud}");

    [Fact]
    public async Task Consulta_respeta_distancia_categoria_estado_y_datos_publicos()
    {
        const double latitud = -17.7974, longitud = -63.1973;
        var primero = await RegistrarReporteAsync(latitud: latitud, longitud: longitud);
        var segundo = await RegistrarReporteAsync(latitud: latitud + 0.0001, longitud: longitud);
        var distante = await RegistrarReporteAsync(latitud: latitud + 0.002, longitud: longitud);
        var otraCategoria = await RegistrarReporteAsync("alumbrado", latitud, longitud);
        var oculto = await RegistrarReporteAsync(latitud: latitud, longitud: longitud);
        await Entorno.EjecutarAsync("UPDATE casos SET eliminado_en = NOW() WHERE id = $1", oculto.CasoId);
        try
        {
            await Entorno.EjecutarAsync("UPDATE reportes SET correo_contacto = 'privado@pruebas.fixa', token_dispositivo = 'privado-token' WHERE codigo = $1", primero.Codigo);
            using var cliente = Anonimo();
            var json = await cliente.GetStringAsync(Ruta(latitud, longitud));
            var filas = JsonSerializer.Deserialize<List<CasoCercanoPublico>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

            Assert.InRange(filas.Count, 2, 10);
            var posicionPrimera = filas.FindIndex(c => c.CasoId == primero.CasoId);
            var posicionSegunda = filas.FindIndex(c => c.CasoId == segundo.CasoId);
            Assert.True(posicionPrimera >= 0 && posicionSegunda > posicionPrimera);
            Assert.Equal(0, filas[posicionPrimera].DistanciaMetros);
            Assert.InRange(filas[posicionSegunda].DistanciaMetros, 1, 30);
            Assert.DoesNotContain(filas, c => c.CasoId == distante.CasoId || c.CasoId == otraCategoria.CasoId || c.CasoId == oculto.CasoId);
            Assert.NotNull(filas[posicionPrimera].Foto);
            Assert.DoesNotContain(primero.Codigo, json);
            Assert.DoesNotContain(primero.Clave, json);
            Assert.DoesNotContain("privado@", json);
            Assert.DoesNotContain("privado-token", json);
            using var documento = JsonDocument.Parse(json);
            var propiedades = documento.RootElement[0].EnumerateObject().Select(p => p.Name).Order().ToArray();
            Assert.Equal(new[] { "casoId", "desde", "distanciaMetros", "estado", "foto", "tipo", "vecinosQueReportaron" }, propiedades);
        }
        finally
        {
            await Entorno.EjecutarAsync("UPDATE casos SET eliminado_en = NULL WHERE id = $1", oculto.CasoId);
        }
    }

    [Fact]
    public async Task Categoria_desactivada_no_tiene_casos_cercanos_publicos()
    {
        const double latitud = -17.7968, longitud = -63.1976;
        var reporte = await RegistrarReporteAsync(latitud: latitud, longitud: longitud);
        using var cliente = Anonimo();
        var ruta = Ruta(latitud, longitud);
        Assert.Contains((await cliente.GetFromJsonAsync<List<CasoCercanoPublico>>(ruta))!, c => c.CasoId == reporte.CasoId);

        try
        {
            await Entorno.EjecutarAsync("UPDATE categorias SET activa = false WHERE codigo = 'bache'");
            Assert.Empty((await cliente.GetFromJsonAsync<List<CasoCercanoPublico>>(ruta))!);
        }
        finally
        {
            await Entorno.EjecutarAsync("UPDATE categorias SET activa = true WHERE codigo = 'bache'");
        }
    }

    [Theory]
    [InlineData("NaN", "-63.1973")]
    [InlineData("-17.7974", "Infinity")]
    [InlineData("1e20", "-63.1973")]
    [InlineData("-91", "-63.1973")]
    public async Task Coordenadas_no_validas_responden_400_y_no_un_error_interno(string latitud, string longitud)
    {
        var respuesta = await Anonimo().GetAsync($"/api/v1/publico/casos/cercanos?categoria=bache&latitud={latitud}&longitud={longitud}");
        await ExigirEstadoAsync(respuesta, HttpStatusCode.BadRequest);
    }
}
