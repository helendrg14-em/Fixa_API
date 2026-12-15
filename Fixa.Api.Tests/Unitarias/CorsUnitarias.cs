using Fixa.Api.Seguridad;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fixa.Api.Tests.Unitarias;

public sealed class CorsUnitarias
{
    private const string Permitido = "https://panel.pruebas.fixa";

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task Preflight_permite_metodos_desde_origen_configurado(string metodo)
    {
        var (resultado, contexto) = await PreflightAsync(Permitido, metodo);
        Assert.True(resultado.IsOriginAllowed);
        Assert.True(resultado.IsPreflightRequest);
        Assert.Equal(Permitido, contexto.Response.Headers["Access-Control-Allow-Origin"].ToString());
        Assert.Contains(metodo, contexto.Response.Headers["Access-Control-Allow-Methods"].ToString().Split(','));
        Assert.Contains("Authorization", resultado.AllowedHeaders);
    }

    [Fact]
    public async Task Preflight_de_origen_no_autorizado_no_recibe_permiso()
    {
        var (resultado, contexto) = await PreflightAsync("https://ajeno.pruebas.fixa", "DELETE");
        Assert.False(resultado.IsOriginAllowed);
        Assert.False(contexto.Response.Headers.ContainsKey("Access-Control-Allow-Origin"));
    }

    [Fact]
    public void Configuracion_no_acepta_origen_global_o_metodos_que_faltan()
    {
        var wildcard = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cors:Origenes:0"] = "*",
        }).Build();
        var incompleta = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cors:Metodos:0"] = "GET",
        }).Build();

        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCorsFixa(wildcard));
        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddCorsFixa(incompleta));
    }

    private static async Task<(CorsResult Resultado, DefaultHttpContext Contexto)> PreflightAsync(string origen, string metodo)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cors:Origenes:0"] = Permitido,
        }).Build();
        using var servicios = new ServiceCollection().AddLogging().AddCorsFixa(config).BuildServiceProvider();
        var contexto = new DefaultHttpContext();
        contexto.Request.Method = "OPTIONS";
        contexto.Request.Headers.Origin = origen;
        contexto.Request.Headers.AccessControlRequestMethod = metodo;
        contexto.Request.Headers.AccessControlRequestHeaders = "Authorization,Content-Type";
        var politica = await servicios.GetRequiredService<ICorsPolicyProvider>().GetPolicyAsync(contexto, null);
        var cors = servicios.GetRequiredService<ICorsService>();
        var resultado = cors.EvaluatePolicy(contexto, politica!);
        cors.ApplyResult(resultado, contexto.Response);
        return (resultado, contexto);
    }
}
