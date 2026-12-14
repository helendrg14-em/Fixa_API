namespace Fixa.Api.Configuracion;

public sealed class ReglasOptions
{
    public int DiasParaRevision { get; set; } = 15;
    public int MaximoFotos { get; set; } = 3;

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<ReglasOptions>().Bind(configuracion.GetSection("Reglas"))
            .Validate(r => r.DiasParaRevision == 15 && r.MaximoFotos == 3,
                "Las reglas aprobadas establecen 15 días para revisión y máximo 3 fotos.")
            .ValidateOnStart();
        return servicios;
    }
}
