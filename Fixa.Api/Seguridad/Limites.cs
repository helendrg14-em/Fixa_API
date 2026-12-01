using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Fixa.Api.Seguridad;

public static class Limites
{
    public const string Login = "login";
    public const string Consulta = "consulta";
    public const string Mapa = "mapa";
    public const string Registro = "registro";
    public const string Panel = "panel";

    public static IServiceCollection AddLimitesDePeticiones(this IServiceCollection servicios) =>
        servicios.AddRateLimiter(opciones =>
        {
            opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            Agregar(opciones, Login, permitidas: 5, ventana: TimeSpan.FromMinutes(1));
            Agregar(opciones, Consulta, permitidas: 30, ventana: TimeSpan.FromMinutes(1));
            Agregar(opciones, Mapa, permitidas: 60, ventana: TimeSpan.FromMinutes(1));
            Agregar(opciones, Registro, permitidas: 10, ventana: TimeSpan.FromMinutes(10));
            // El panel llama siempre desde el mismo servidor: además de la IP, el límite cuenta al funcionario.
            Agregar(opciones, Panel, permitidas: 10, ventana: TimeSpan.FromMinutes(10),
                porUsuario: true);
        });

    private static void Agregar(RateLimiterOptions opciones, string nombre, int permitidas, TimeSpan ventana, bool porUsuario = false) =>
        opciones.AddPolicy(nombre, contexto => RateLimitPartition.GetFixedWindowLimiter(
            (porUsuario ? contexto.User.FindFirstValue(ClaimTypes.NameIdentifier) : null, contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida"),
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitidas, Window = ventana, QueueLimit = 0 }));
}
