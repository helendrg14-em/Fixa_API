using Fixa.Api.Modelos;

namespace Fixa.Api.Servicios.Notificaciones;

public record Aviso(string Titulo, string Mensaje);

public interface ICanalNotificacion
{
    CanalNotificacion Canal { get; }

    Task<bool> EnviarAsync(string destino, Aviso aviso, CancellationToken cancelacion);
}
