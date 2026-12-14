using System.Text.Json;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fixa.Api.Tests.Unitarias;

public sealed class ManejadorErroresUnitarias
{
    [Theory]
    [InlineData("cuadrillas_unidad_id_nombre_unique", "cuadrilla")]
    [InlineData("plantillas_notificacion_estado_unique", "plantilla")]
    [InlineData("usuarios_correo_unique", "cuenta")]
    [InlineData("categorias_codigo_unique", "categoría")]
    public async Task Duplicados_conocidos_devuelven_409_sin_detalles_internos(string restriccion, string palabra)
    {
        var error = new DbUpdateException("SQL privado", ErrorBd(PostgresErrorCodes.UniqueViolation, restriccion));
        var (estado, respuesta) = await ManejarAsync(error);

        Assert.Equal(409, estado);
        Assert.Contains(palabra, respuesta.GetProperty("title").GetString());
        Assert.DoesNotContain(restriccion, respuesta.GetRawText());
        Assert.DoesNotContain("SQL privado", respuesta.GetRawText());
        Assert.DoesNotContain("dato privado", respuesta.GetRawText());
    }

    [Theory]
    [InlineData(PostgresErrorCodes.ForeignKeyViolation, "cuadrillas_unidad_id_nombre_unique")]
    [InlineData(PostgresErrorCodes.UniqueViolation, "otra_restriccion")]
    [InlineData(PostgresErrorCodes.UniqueViolation, "reportes_clave_idempotencia_unique")]
    public async Task Otros_errores_no_se_disfrazan_de_conflicto(string codigo, string restriccion)
    {
        var (estado, respuesta) = await ManejarAsync(new DbUpdateException("SQL privado", ErrorBd(codigo, restriccion)));

        Assert.Equal(500, estado);
        Assert.DoesNotContain(restriccion, respuesta.GetRawText());
        Assert.DoesNotContain("dato privado", respuesta.GetRawText());
    }

    [Fact]
    public async Task La_validacion_previa_del_nombre_tambien_devuelve_409()
    {
        var (estado, respuesta) = await ManejarAsync(new ConflictoUnicidadException("Ya existe una cuadrilla con ese nombre en la unidad."));

        Assert.Equal(409, estado);
        Assert.Contains("cuadrilla", respuesta.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Se_distingue_identidad_invalida_de_permiso_insuficiente()
    {
        Assert.Equal(401, (await ManejarAsync(new IdentidadTokenInvalidaException())).Estado);
        Assert.Equal(403, (await ManejarAsync(new UnauthorizedAccessException())).Estado);
    }

    private static PostgresException ErrorBd(string codigo, string restriccion) =>
        new("dato privado", "ERROR", "ERROR", codigo, detail: "dato privado", constraintName: restriccion);

    private static async Task<(int Estado, JsonElement Respuesta)> ManejarAsync(Exception error)
    {
        using var servicios = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
        var contexto = new DefaultHttpContext { RequestServices = servicios };
        contexto.Request.Headers.Accept = "application/json";
        using var cuerpo = new MemoryStream();
        contexto.Response.Body = cuerpo;
        var manejador = new ManejadorErrores(servicios.GetRequiredService<IProblemDetailsService>(), NullLogger<ManejadorErrores>.Instance);

        Assert.True(await manejador.TryHandleAsync(contexto, error, CancellationToken.None));
        using var documento = JsonDocument.Parse(cuerpo.ToArray());
        return (contexto.Response.StatusCode, documento.RootElement.Clone());
    }
}
