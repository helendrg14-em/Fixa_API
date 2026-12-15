using System.Security.Claims;
using Fixa.Api.Configuracion;
using Fixa.Api.Seguridad;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Tests.Unitarias;

public sealed class LimitesUnitarias
{
    [Fact]
    public void Conserva_los_cinco_limites_y_ventanas_originales()
    {
        using var servicios = new ServiceCollection().AddLimitesDePeticiones(Config()).BuildServiceProvider();
        var l = servicios.GetRequiredService<IOptions<LimitesOptions>>().Value;

        Assert.Equal((5, 1), (l.Login.Permitidas, l.Login.VentanaMinutos));
        Assert.Equal((30, 1), (l.Consulta.Permitidas, l.Consulta.VentanaMinutos));
        Assert.Equal((60, 1), (l.Mapa.Permitidas, l.Mapa.VentanaMinutos));
        Assert.Equal((10, 10), (l.Registro.Permitidas, l.Registro.VentanaMinutos));
        Assert.Equal((10, 10), (l.Panel.Permitidas, l.Panel.VentanaMinutos));
    }

    [Theory]
    [InlineData("Login:Permitidas", "0")]
    [InlineData("Login:Permitidas", "6")]
    [InlineData("Registro:VentanaMinutos", "1")]
    [InlineData("Panel:VentanaMinutos", "-1")]
    [InlineData("Consulta:VentanaMinutos", "61")]
    public void Configuracion_insegura_es_rechazada(string clave, string valor)
    {
        using var servicios = new ServiceCollection().AddLimitesDePeticiones(Config(new() { [$"Limites:{clave}"] = valor })).BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => servicios.GetRequiredService<IOptions<LimitesOptions>>().Value);
    }

    [Fact]
    public async Task Middleware_rechaza_exceso_con_429_y_separa_ip_y_usuario()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddLimitesDePeticiones(Config(new()
        {
            ["Limites:Login:Permitidas"] = "2",
            ["Limites:Panel:Permitidas"] = "1",
        }));
        await using var app = builder.Build();
        var pipeline = new ApplicationBuilder(app.Services);
        pipeline.UseRateLimiter();
        pipeline.Run(contexto =>
        {
            contexto.Response.StatusCode = 200;
            return Task.CompletedTask;
        });
        var atender = pipeline.Build();

        Assert.Equal(200, await PedirAsync(atender, app.Services, Limites.Login, "10.2.4.1"));
        Assert.Equal(200, await PedirAsync(atender, app.Services, Limites.Login, "10.2.4.1"));
        Assert.Equal(429, await PedirAsync(atender, app.Services, Limites.Login, "10.2.4.1"));
        Assert.Equal(200, await PedirAsync(atender, app.Services, Limites.Login, "10.2.4.2"));

        Assert.Equal(200, await PedirAsync(atender, app.Services, Limites.Panel, "10.9.0.1", "11"));
        Assert.Equal(429, await PedirAsync(atender, app.Services, Limites.Panel, "10.9.0.1", "11"));
        Assert.Equal(200, await PedirAsync(atender, app.Services, Limites.Panel, "10.9.0.1", "12"));
    }

    private static IConfiguration Config(Dictionary<string, string?>? valores = null) =>
        new ConfigurationBuilder().AddInMemoryCollection(valores ?? []).Build();

    private static async Task<int> PedirAsync(RequestDelegate atender, IServiceProvider servicios, string politica, string ip, string? usuario = null)
    {
        using var alcance = servicios.CreateScope();
        var contexto = new DefaultHttpContext { RequestServices = alcance.ServiceProvider };
        contexto.Connection.RemoteIpAddress = IPAddress.Parse(ip);
        if (usuario is not null)
            contexto.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, usuario)], "Bearer"));
        contexto.SetEndpoint(new Endpoint(_ => Task.CompletedTask,
            new EndpointMetadataCollection(new EnableRateLimitingAttribute(politica)), politica));

        await atender(contexto);
        return contexto.Response.StatusCode;
    }
}
