using System.Net.Http.Headers;
using Fixa.Api.Modelos;

namespace Fixa.Api.Tests.Infraestructura;

public sealed record ReporteCreado(string Codigo, string Clave, long CasoId);

[Collection(ColeccionApi.Nombre)]
public abstract class PruebaApi(EntornoPruebas entorno)
{
    protected const double Latitud = -17.7833, Longitud = -63.1821;
    protected const double LatitudFuera = -16.5000, LongitudFuera = -68.1500;

    protected static readonly byte[] FotoJpg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];

    protected EntornoPruebas Entorno => entorno;

    protected HttpClient Anonimo(string? ip = null)
    {
        var cliente = entorno.Api.CreateClient();
        if (ip is not null)
            cliente.DefaultRequestHeaders.Add(IpDePrueba.Cabecera, ip);
        return cliente;
    }

    protected async Task<HttpClient> ComoAsync(string correo)
    {
        var cliente = entorno.Api.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await entorno.TokenAsync(correo));
        return cliente;
    }

    protected static Dictionary<string, string> FormularioValido(string categoria = "bache", double latitud = Latitud, double longitud = Longitud)
    {
        var formulario = new Dictionary<string, string>
        {
            ["categoria"] = categoria,
            ["latitud"] = latitud.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["longitud"] = longitud.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["tipoIncidencia"] = categoria == "alumbrado" ? "luminaria_apagada" : "bache",
            ["descripcion"] = "Reporte de prueba automática",
            ["claveIdempotencia"] = Guid.NewGuid().ToString("N"),
        };
        if (categoria == "alumbrado")
            formulario["numeroLuminarias"] = "2";
        return formulario;
    }

    protected static MultipartFormDataContent Multipart(Dictionary<string, string> campos, params byte[][] fotos)
    {
        var contenido = new MultipartFormDataContent();
        foreach (var (nombre, valor) in campos)
            contenido.Add(new StringContent(valor), nombre);
        foreach (var foto in fotos)
        {
            var archivo = new ByteArrayContent(foto);
            archivo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            contenido.Add(archivo, "fotos", "foto.jpg");
        }
        return contenido;
    }

    protected Task<HttpResponseMessage> EnviarReporteAsync(Dictionary<string, string> campos, params byte[][] fotos) =>
        Anonimo().PostAsync("/api/v1/publico/reportes", Multipart(campos, fotos));

    protected static async Task<string> DescribirRespuestaAsync(HttpResponseMessage respuesta) =>
        $"HTTP {(int)respuesta.StatusCode} ({respuesta.StatusCode}) - Cuerpo: {await respuesta.Content.ReadAsStringAsync()}";

    protected static async Task ExigirEstadoAsync(HttpResponseMessage respuesta, HttpStatusCode esperado)
    {
        if (respuesta.StatusCode != esperado)
            Assert.Fail($"Se esperaba HTTP {(int)esperado} ({esperado}). {await DescribirRespuestaAsync(respuesta)}");
    }

    protected async Task<ReporteCreado> RegistrarReporteAsync(string categoria = "bache", double latitud = Latitud, double longitud = Longitud)
    {
        var respuesta = await EnviarReporteAsync(FormularioValido(categoria, latitud, longitud), FotoJpg);
        await ExigirEstadoAsync(respuesta, HttpStatusCode.Created);
        var cuerpo = (await respuesta.Content.ReadFromJsonAsync<RespuestaRegistro>())!;
        var casoId = await entorno.EscalarAsync<long>("SELECT caso_id FROM reportes WHERE codigo = $1", cuerpo.Codigo);
        return new ReporteCreado(cuerpo.Codigo, cuerpo.Clave, casoId);
    }

    protected Task<string?> EstadoAsync(long casoId) =>
        entorno.EscalarAsync<string>("SELECT estado FROM casos WHERE id = $1", casoId);

    protected async Task<long> CasoEnAsync(EstadoCaso destino) => (await ReporteEnAsync(destino)).CasoId;

    protected async Task<ReporteCreado> ReporteEnAsync(EstadoCaso destino)
    {
        var reporte = await RegistrarReporteAsync();
        var caso = reporte.CasoId;
        var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        var tecnico = await ComoAsync(Usuarios.TecnicoCuadrillaA);

        var pasos = new (EstadoCaso Llega, Func<Task<HttpResponseMessage>> Paso)[]
        {
            (EstadoCaso.EnRevision, () => supervisor.PatchAsJsonAsync($"/api/v1/panel/casos/{caso}/estado", new { estado = "en_revision" })),
            (EstadoCaso.Asignada, () => supervisor.PatchAsJsonAsync($"/api/v1/panel/casos/{caso}/prioridad", new { prioridad = "alta", justificacion = "Afecta a una avenida principal." })),
            (EstadoCaso.Programada, () => supervisor.PostAsJsonAsync($"/api/v1/panel/casos/{caso}/programaciones", new { cuadrillaId = 1, fecha = HoraBolivia.Hoy() })),
            (EstadoCaso.EnAtencion, () => tecnico.PostAsync($"/api/v1/panel/ordenes/{caso}/inicio", null)),
            (EstadoCaso.PendienteValidacion, () => tecnico.PostAsync($"/api/v1/panel/ordenes/{caso}/intervenciones", Multipart(new()
            {
                ["trabajoRealizado"] = "Se rellenó el bache con asfalto.",
                ["tipoEvidencia"] = "fotografia",
            }, FotoJpg))),
        };

        foreach (var (llega, paso) in pasos)
        {
            if (destino == EstadoCaso.Recibida)
                break;
            var respuesta = await paso();
            Assert.True(respuesta.IsSuccessStatusCode, $"No se pudo llegar a {llega}: {await respuesta.Content.ReadAsStringAsync()}");
            if (llega == destino)
                break;
        }
        Assert.Equal(destino.ABd(), await EstadoAsync(caso));
        return reporte;
    }

    protected Task<long> IntervencionPendienteAsync(long casoId) =>
        entorno.EscalarAsync<long>("SELECT id FROM intervenciones WHERE caso_id = $1 AND estado_validacion = 'pendiente'", casoId)!;

    private sealed record RespuestaRegistro(string Codigo, string Clave);
}
