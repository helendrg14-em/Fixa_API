using System.Security.Claims;
using System.Threading.RateLimiting;
using Fixa.Api.Configuracion;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Seguridad;

public static class Limites
{
    public const string Login = "login";
    public const string Consulta = "consulta";
    public const string Mapa = "mapa";
    public const string Registro = "registro";
    public const string Panel = "panel";

    public static IServiceCollection AddLimitesDePeticiones(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<LimitesOptions>()
            .Bind(configuracion.GetSection("Limites"))
            .Validate(limites => limites.EsValida(), "Limites contiene una ventana o cantidad de peticiones fuera del rango seguro.")
            .ValidateOnStart();
        servicios.AddRateLimiter(_ => { });
        servicios.AddOptions<RateLimiterOptions>().Configure<IOptions<LimitesOptions>>((opciones, configuradas) =>
        {
            var limites = configuradas.Value;
            opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            Agregar(opciones, Login, limites.Login);
            Agregar(opciones, Consulta, limites.Consulta);
            Agregar(opciones, Mapa, limites.Mapa);
            Agregar(opciones, Registro, limites.Registro);
            // El panel llama desde el mismo servidor: el límite cuenta también al funcionario.
            Agregar(opciones, Panel, limites.Panel, porUsuario: true);
        });
        return servicios;
    }

    private static void Agregar(RateLimiterOptions opciones, string nombre, LimitePeticionOptions limite, bool porUsuario = false) =>
        opciones.AddPolicy(nombre, contexto => RateLimitPartition.GetFixedWindowLimiter(
            (porUsuario ? contexto.User.FindFirstValue(ClaimTypes.NameIdentifier) : null, contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida"),
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limite.Permitidas, Window = TimeSpan.FromMinutes(limite.VentanaMinutos), QueueLimit = 0 }));
}
