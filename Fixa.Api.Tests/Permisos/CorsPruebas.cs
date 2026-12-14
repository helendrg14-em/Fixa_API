using Fixa.Api.Tests.Infraestructura;
using Microsoft.AspNetCore.Hosting;

namespace Fixa.Api.Tests.Permisos;

public sealed class CorsPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Theory]
    [InlineData("PUT", "https://panel.pruebas.fixa", true)]
    [InlineData("DELETE", "https://panel.pruebas.fixa", true)]
    [InlineData("DELETE", "https://ajeno.pruebas.fixa", false)]
    public async Task Preflight_de_cuadrillas_respeta_politica(string metodo, string origen, bool permitido)
    {
        using var fabrica = Entorno.Api.WithWebHostBuilder(builder =>
            builder.UseSetting("Cors:Origenes:0", "https://panel.pruebas.fixa"));
        using var cliente = fabrica.CreateClient();
        using var solicitud = new HttpRequestMessage(HttpMethod.Options, "/api/v1/panel/cuadrillas/1");
        solicitud.Headers.Add("Origin", origen);
        solicitud.Headers.Add("Access-Control-Request-Method", metodo);
        solicitud.Headers.Add("Access-Control-Request-Headers", "Authorization,Content-Type");

        var respuesta = await cliente.SendAsync(solicitud);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal(permitido, respuesta.Headers.Contains("Access-Control-Allow-Origin"));
        if (permitido)
            Assert.Equal(origen, respuesta.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }
}
