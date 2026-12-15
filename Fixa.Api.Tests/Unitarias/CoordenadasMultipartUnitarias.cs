using System.Globalization;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Reportes.Categorias;
using Fixa.Api.Servicios.Reportes.Validacion;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Fixa.Api.Tests.Unitarias;

public sealed class CoordenadasMultipartUnitarias
{
    [Theory]
    [InlineData("es-BO", "vecino", "-17.7833", "-63.1821")]
    [InlineData("es-BO", "asistido", "-17.7833", "-63.1821")]
    [InlineData("en-US", "vecino", "-17.7833", "-63.1821")]
    [InlineData("en-US", "asistido", "-17.7833", "-63.1821")]
    [InlineData("es-BO", "vecino", "-17,7833", "-63,1821")]
    [InlineData("es-BO", "asistido", "-17,7833", "-63,1821")]
    [InlineData("en-US", "vecino", "-17,7833", "-63,1821")]
    [InlineData("en-US", "asistido", "-17,7833", "-63,1821")]
    public async Task Los_formularios_de_registro_no_dependen_de_la_cultura(string cultura, string registro, string latitud, string longitud)
    {
        var captura = new CapturaCoordenadas();
        await using var aplicacion = await CrearAplicacionAsync(cultura, captura);
        using var cliente = aplicacion.GetTestClient();
        using var formulario = Formulario(latitud, longitud);
        using var respuesta = await cliente.PostAsync($"/__pruebas/coordenadas/{registro}", formulario);
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        if (respuesta.StatusCode != HttpStatusCode.Created)
            Assert.Fail($"Cultura {cultura}, registro {registro}. Coordenadas interpretadas: " +
                $"{captura.Latitud?.ToString("R", CultureInfo.InvariantCulture)}, " +
                $"{captura.Longitud?.ToString("R", CultureInfo.InvariantCulture)}. " +
                $"Se esperaba HTTP 201. HTTP {(int)respuesta.StatusCode}. Cuerpo: {cuerpo}");

        Assert.Equal(-17.7833, captura.Latitud);
        Assert.Equal(-63.1821, captura.Longitud);
    }

    [Theory]
    [InlineData("es-BO", "vecino", "-17.783,3", "-63.1821", 400)]
    [InlineData("en-US", "asistido", "-17,783.3", "-63.1821", 400)]
    [InlineData("es-BO", "vecino", "NaN", "-63.1821", 422)]
    [InlineData("en-US", "asistido", "-17.7833", "Infinity", 422)]
    [InlineData("es-BO", "vecino", "-91", "-63.1821", 422)]
    public async Task Formato_ambiguo_y_coordenadas_fuera_de_rango_se_rechazan(string cultura, string registro, string latitud, string longitud, int estado)
    {
        var captura = new CapturaCoordenadas();
        await using var aplicacion = await CrearAplicacionAsync(cultura, captura);
        using var cliente = aplicacion.GetTestClient();
        using var formulario = Formulario(latitud, longitud);
        using var respuesta = await cliente.PostAsync($"/__pruebas/coordenadas/{registro}", formulario);
        if ((int)respuesta.StatusCode != estado)
            Assert.Fail($"Se esperaba HTTP {estado}. HTTP {(int)respuesta.StatusCode}. Cuerpo: {await respuesta.Content.ReadAsStringAsync()}");
    }

    [Fact]
    public async Task Las_coordenadas_conservan_la_fuente_de_formulario_de_ambos_contratos()
    {
        await using var aplicacion = await CrearAplicacionAsync("es-BO", new CapturaCoordenadas());
        var explorador = aplicacion.Services.GetRequiredService<IApiDescriptionGroupCollectionProvider>();
        var registros = explorador.ApiDescriptionGroups.Items.SelectMany(grupo => grupo.Items)
            .Where(api => api.RelativePath?.StartsWith("__pruebas/coordenadas/") == true)
            .ToArray();
        Assert.Equal(2, registros.Length);

        Assert.All(registros, registro =>
        {
            var latitud = Assert.Single(registro.ParameterDescriptions, parametro => parametro.Name == "Latitud");
            var longitud = Assert.Single(registro.ParameterDescriptions, parametro => parametro.Name == "Longitud");
            Assert.Equal(BindingSource.Form, latitud.Source);
            Assert.Equal(BindingSource.Form, longitud.Source);
        });
    }

    private static async Task<WebApplication> CrearAplicacionAsync(string cultura, CapturaCoordenadas captura)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        builder.WebHost.UseTestServer();
        ValidacionEnEspanol.AddControllersEnEspanol(builder.Services)
            .AddApplicationPart(typeof(RegistroMultipartPruebasController).Assembly);
        builder.Services.AddSingleton(captura);
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ManejadorErrores>();

        var app = builder.Build();
        app.Use(async (contexto, siguiente) =>
        {
            var anterior = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultura);
                await siguiente(contexto);
            }
            finally
            {
                CultureInfo.CurrentCulture = anterior;
            }
        });
        app.UseExceptionHandler();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private static MultipartFormDataContent Formulario(string latitud, string longitud)
    {
        var datos = new MultipartFormDataContent();
        datos.Add(new StringContent("bache"), "categoria");
        datos.Add(new StringContent(latitud), "latitud");
        datos.Add(new StringContent(longitud), "longitud");
        datos.Add(new StringContent("bache"), "tipoIncidencia");
        datos.Add(new StringContent("Reporte de prueba"), "descripcion");
        datos.Add(new StringContent(Guid.NewGuid().ToString("N")), "claveIdempotencia");
        datos.Add(new StringContent("telefono"), "canal");
        return datos;
    }
}

// Controlador de prueba: ejecuta el model binding MVC y la cadena real de validacion,
// antes de cualquier acceso a la base de datos. No pertenece al ensamblado de la API.
public sealed class CapturaCoordenadas
{
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
}

[ApiController]
[Route("__pruebas/coordenadas")]
public sealed class RegistroMultipartPruebasController(CapturaCoordenadas captura) : ControllerBase
{
    [HttpPost("vecino")]
    public IActionResult Vecino([FromForm] SolicitudReporte solicitud) =>
        Validar(solicitud.Categoria, solicitud.Latitud, solicitud.Longitud, solicitud.TipoIncidencia,
            solicitud.Descripcion, solicitud.ClaveIdempotencia);

    [HttpPost("asistido")]
    public IActionResult Asistido([FromForm] SolicitudReporteAsistido solicitud) =>
        Validar(solicitud.Categoria, solicitud.Latitud, solicitud.Longitud, solicitud.TipoIncidencia,
            solicitud.Descripcion, solicitud.ClaveIdempotencia);

    private IActionResult Validar(string categoria, double? latitud, double? longitud, string tipo, string descripcion, string idempotencia)
    {
        captura.Latitud = latitud;
        captura.Longitud = longitud;
        CadenasDeValidacion.ParaReporteNuevo().Exigir(new DatosAValidar(
            Reporte: new DatosReporte(latitud, longitud, tipo, descripcion, null, null),
            Categoria: ValoresBd.DesdeBd<CodigoCategoria>(categoria),
            ClaveIdempotencia: idempotencia));
        return StatusCode(StatusCodes.Status201Created);
    }
}
