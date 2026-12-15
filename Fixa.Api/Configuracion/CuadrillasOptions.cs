namespace Fixa.Api.Configuracion;

public sealed class CuadrillasOptions
{
    public string[] Turnos { get; set; } = ["Mañana", "Tarde"];

    public static IServiceCollection Registrar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<CuadrillasOptions>()
            .Configure(o => o.Turnos = configuracion.GetSection("Cuadrillas:Turnos").Get<string[]>() ?? o.Turnos)
            .Validate(o => o.Turnos is { Length: 2 }
                && o.Turnos.SequenceEqual(["Mañana", "Tarde"], StringComparer.Ordinal),
                "Los turnos aprobados son Mañana y Tarde.")
            .ValidateOnStart();
        return servicios;
    }
}
