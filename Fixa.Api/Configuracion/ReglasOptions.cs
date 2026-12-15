namespace Fixa.Api.Configuracion;

public sealed class ReglasOptions
{
    public int DiasParaRevision { get; set; } = 15;
    public int MaximoFotos { get; set; } = 3;
    public int MaximoMegasPorFoto { get; set; } = 3;

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<ReglasOptions>().Bind(configuracion.GetSection("Reglas"))
            .Validate(r => r.DiasParaRevision is >= 1 and <= 90,
                "Reglas:DiasParaRevision debe estar entre 1 y 90 días.")
            .Validate(r => r.MaximoFotos is >= 1 and <= 10,
                "Reglas:MaximoFotos debe estar entre 1 y 10.")
            .Validate(r => r.MaximoMegasPorFoto is >= 1 and <= 10,
                "Reglas:MaximoMegasPorFoto debe estar entre 1 y 10.")
            .ValidateOnStart();
        return servicios;
    }
}
