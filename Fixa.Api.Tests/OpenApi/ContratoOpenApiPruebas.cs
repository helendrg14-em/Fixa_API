using System.Text.Json;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.OpenApi;

[Collection(ColeccionApi.Nombre)]
public sealed class ContratoOpenApiPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    private async Task<JsonDocument> DocumentoAsync()
    {
        var respuesta = await Anonimo().GetAsync("/openapi/v1.json");
        respuesta.EnsureSuccessStatusCode();
        return JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task El_bearer_se_documenta_solo_en_operaciones_protegidas()
    {
        using var documento = await DocumentoAsync();
        var rutas = documento.RootElement.GetProperty("paths");

        Assert.True(Operacion(rutas, "/api/v1/panel/plantillas-notificacion", "get").GetProperty("security").EnumerateArray().Any());
        Assert.True(Operacion(rutas, "/api/v1/panel/auth/yo", "get").GetProperty("security").EnumerateArray().Any());

        Assert.False(Operacion(rutas, "/api/v1/panel/auth/login", "post").TryGetProperty("security", out _));
        foreach (var (ruta, verbo) in new[]
        {
            ("/api/v1/publico/reportes", "post"),
            ("/api/v1/publico/seguimiento", "post"),
            ("/api/v1/publico/revisiones", "post"),
            ("/api/v1/publico/conformidad", "post"),
            ("/api/v1/publico/dispositivo", "patch"),
            ("/api/v1/publico/casos/{casoId}/apoyos", "post"),
        })
        {
            var operacion = Operacion(rutas, ruta, verbo);
            Assert.False(operacion.TryGetProperty("security", out _), $"{verbo.ToUpperInvariant()} {ruta} debe ser anónimo.");
            Assert.False(operacion.GetProperty("responses").TryGetProperty("401", out _), $"{verbo.ToUpperInvariant()} {ruta} no documenta autenticación JWT.");
        }
    }

    [Fact]
    public async Task Los_contratos_publicos_exponen_sus_esquemas_parametros_y_respuestas()
    {
        using var documento = await DocumentoAsync();
        var raiz = documento.RootElement;
        var rutas = raiz.GetProperty("paths");

        var registro = Operacion(rutas, "/api/v1/publico/reportes", "post");
        Assert.True(registro.GetProperty("responses").TryGetProperty("201", out _));
        Assert.True(registro.GetProperty("responses").TryGetProperty("200", out _));
        var multipart = registro.GetProperty("requestBody").GetProperty("content").GetProperty("multipart/form-data");
        var formulario = Esquema(raiz, multipart.GetProperty("schema"));
        Assert.True(formulario.GetProperty("properties").TryGetProperty("fotos", out _));
        Assert.True(formulario.GetProperty("properties").TryGetProperty("latitud", out _));
        Assert.True(formulario.GetProperty("properties").TryGetProperty("longitud", out _));

        var cercanos = Operacion(rutas, "/api/v1/publico/casos/cercanos", "get");
        var nombresParametros = cercanos.GetProperty("parameters").EnumerateArray()
            .Select(parametro => parametro.GetProperty("name").GetString()).ToHashSet();
        Assert.Contains("categoria", nombresParametros);
        Assert.Contains("latitud", nombresParametros);
        Assert.Contains("longitud", nombresParametros);
        Assert.True(cercanos.GetProperty("responses").TryGetProperty("200", out _));

        var mapa = Operacion(rutas, "/api/v1/publico/mapa", "get");
        Assert.True(mapa.GetProperty("responses").TryGetProperty("200", out _));
        Assert.True(raiz.GetProperty("components").GetProperty("schemas").TryGetProperty("CasoCercanoPublico", out _));
        Assert.True(raiz.GetProperty("components").GetProperty("schemas").TryGetProperty("CategoriaSalida", out _));
        Assert.True(raiz.GetProperty("components").GetProperty("schemas").TryGetProperty("SeguimientoSalida", out _));
    }

    private static JsonElement Operacion(JsonElement rutas, string ruta, string verbo) => rutas.GetProperty(ruta).GetProperty(verbo);

    private static JsonElement Esquema(JsonElement raiz, JsonElement esquema)
    {
        if (esquema.TryGetProperty("$ref", out var referencia))
        {
            var nombre = referencia.GetString()!.Split('/')[^1];
            return raiz.GetProperty("components").GetProperty("schemas").GetProperty(nombre);
        }
        return esquema;
    }
}
