using System.ComponentModel.DataAnnotations;

namespace Fixa.Api.Configuracion;

public sealed class PaginacionOptions
{
    [Range(1, 100)] public int TamanoPaginaCasos { get; set; } = 20;
    [Range(1, 100)] public int MaximoCercanosPublico { get; set; } = 10;
    [Range(1, 1000)] public int MaximoNotificaciones { get; set; } = 200;
    [Range(1, 366)] public int DiasIndicadoresPorDefecto { get; set; } = 30;
    [Range(1, 366)] public int DiasIndicadoresMaximo { get; set; } = 366;
    [Range(1, 5000)] public int MaximoPuntosMapa { get; set; } = 5000;

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<PaginacionOptions>()
            .Bind(configuracion.GetSection("Paginacion"))
            .ValidateDataAnnotations()
            .Validate(p => p.DiasIndicadoresPorDefecto <= p.DiasIndicadoresMaximo,
                "El periodo predeterminado de indicadores no puede superar el máximo.")
            .ValidateOnStart();
        return servicios;
    }
}
