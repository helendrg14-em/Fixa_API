using System.Text.Json;
using Fixa.Api.Dtos;
using Fixa.Api.Seguridad;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Fixa.Api.Tests.Unitarias;

public sealed class DecisionesExplicitasUnitarias
{
    [Theory]
    [InlineData("{}", false, null)]
    [InlineData("{\"aprobar\":null}", false, null)]
    [InlineData("{\"aprobar\":true}", true, true)]
    [InlineData("{\"aprobar\":false}", true, false)]
    public async Task Validacion_requiere_un_booleano_explicito(string json, bool valido, bool? decision)
    {
        var solicitud = JsonSerializer.Deserialize<SolicitudValidacion>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Equal(decision, solicitud.Aprobar);
        Assert.Equal(valido, await EsValidaAsync(solicitud));
    }

    [Theory]
    [InlineData("{}", false, null)]
    [InlineData("{\"aceptar\":null}", false, null)]
    [InlineData("{\"aceptar\":true}", true, true)]
    [InlineData("{\"aceptar\":false}", true, false)]
    public async Task Revision_requiere_un_booleano_explicito(string json, bool valido, bool? decision)
    {
        var solicitud = JsonSerializer.Deserialize<SolicitudRespuestaRevision>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        Assert.Equal(decision, solicitud.Aceptar);
        Assert.Equal(valido, await EsValidaAsync(solicitud));
    }

    private static async Task<bool> EsValidaAsync(object solicitud)
    {
        var builder = WebApplication.CreateBuilder();
        ValidacionEnEspanol.AddControllersEnEspanol(builder.Services);
        await using var app = builder.Build();
        using var alcance = app.Services.CreateScope();
        var contexto = new ActionContext(
            new DefaultHttpContext { RequestServices = alcance.ServiceProvider },
            new RouteData(), new ActionDescriptor());
        alcance.ServiceProvider.GetRequiredService<IObjectModelValidator>()
            .Validate(contexto, null, string.Empty, solicitud);

        return contexto.ModelState.IsValid;
    }
}
