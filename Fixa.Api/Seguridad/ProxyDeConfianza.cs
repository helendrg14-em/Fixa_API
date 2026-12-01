using Microsoft.AspNetCore.HttpOverrides;

namespace Fixa.Api.Seguridad;

public static class ProxyDeConfianza
{
    private const string Interruptor = "Proxy:DetrasDeRender";

    public static IServiceCollection AddProxyDeConfianza(this IServiceCollection servicios, IConfiguration configuracion)
    {
        if (!configuracion.GetValue<bool>(Interruptor))
            return servicios;

        return servicios.Configure<ForwardedHeadersOptions>(opciones =>
        {
            opciones.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            opciones.ForwardLimit = 1;
            opciones.KnownIPNetworks.Clear();
            opciones.KnownProxies.Clear();
        });
    }

    public static IApplicationBuilder UseProxyDeConfianza(this WebApplication app) =>
        app.Configuration.GetValue<bool>(Interruptor) ? app.UseForwardedHeaders() : app;
}
