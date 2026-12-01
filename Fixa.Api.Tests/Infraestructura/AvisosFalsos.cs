using System.Collections.Concurrent;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Notificaciones;

namespace Fixa.Api.Tests.Infraestructura;

public sealed class AvisosFalsos : ICanalNotificacion
{
    public ConcurrentQueue<(string Destino, Aviso Aviso)> Enviados { get; } = new();

    public CanalNotificacion Canal => CanalNotificacion.Push;

    public Task<bool> EnviarAsync(string destino, Aviso aviso, CancellationToken cancelacion)
    {
        if (destino.Contains("caido", StringComparison.Ordinal))
            throw new InvalidOperationException("Canal caído.");
        Enviados.Enqueue((destino, aviso));
        return Task.FromResult(!destino.Contains("vencido", StringComparison.Ordinal));
    }
}
