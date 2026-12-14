using System.ComponentModel.DataAnnotations;

namespace Fixa.Api.Configuracion;

public sealed class JwtOptions
{
    [Range(1, 15)] public int DuracionMinutos { get; set; } = 15;

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<JwtOptions>().Bind(configuracion.GetSection("Jwt"))
            .ValidateDataAnnotations().ValidateOnStart();
        return servicios;
    }
}
