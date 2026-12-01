using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace Fixa.Api.Tests.Infraestructura;

public sealed class IpDePrueba : IStartupFilter
{
    public const string Cabecera = "X-Ip-Prueba";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> siguiente) => app =>
    {
        app.Use((contexto, continuar) =>
        {
            contexto.Connection.RemoteIpAddress = contexto.Request.Headers.TryGetValue(Cabecera, out var ip)
                ? IPAddress.Parse(ip.ToString())
                : new IPAddress(Random.Shared.Next(0x0A000001, 0x0AFFFFFE));
            return continuar(contexto);
        });
        siguiente(app);
    };
}
