using System.ComponentModel.DataAnnotations;

namespace Fixa.Api.Configuracion;

public sealed class SeguridadOptions
{
    [Range(12, 14)] public int CostoBcrypt { get; set; } = 12;
    [Range(10, 14)] public int CostoClaveVecino { get; set; } = 10;

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<SeguridadOptions>().Bind(configuracion.GetSection("Seguridad"))
            .ValidateDataAnnotations().ValidateOnStart();
        return servicios;
    }
}
