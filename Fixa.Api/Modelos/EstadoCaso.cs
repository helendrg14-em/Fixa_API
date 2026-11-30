namespace Fixa.Api.Modelos;

public enum EstadoCaso
{
    Recibida,
    EnRevision,
    Asignada,
    Programada,
    EnAtencion,
    PendienteValidacion,
    Cerrada,
    Rechazada,
    Duplicada,
    Derivada,
}

public static class EstadoCasoReglas
{
    private static readonly Dictionary<EstadoCaso, EstadoCaso[]> transiciones = new()
    {
        [EstadoCaso.Recibida] = [EstadoCaso.EnRevision],
        [EstadoCaso.EnRevision] = [EstadoCaso.Asignada, EstadoCaso.Rechazada, EstadoCaso.Duplicada],
        [EstadoCaso.Asignada] = [EstadoCaso.Programada, EstadoCaso.Derivada],
        [EstadoCaso.Programada] = [EstadoCaso.Programada, EstadoCaso.EnAtencion],
        [EstadoCaso.EnAtencion] = [EstadoCaso.PendienteValidacion],
        [EstadoCaso.PendienteValidacion] = [EstadoCaso.Cerrada, EstadoCaso.EnAtencion],
        [EstadoCaso.Cerrada] = [EstadoCaso.Asignada],
    };

    public static bool PuedePasarA(this EstadoCaso actual, EstadoCaso nuevo) =>
        transiciones.TryGetValue(actual, out var destinos) && destinos.Contains(nuevo);

    public static bool EsFinal(this EstadoCaso estado) =>
        estado is EstadoCaso.Cerrada or EstadoCaso.Rechazada or EstadoCaso.Duplicada or EstadoCaso.Derivada;

    public static readonly string[] FinalesBd = Enum.GetValues<EstadoCaso>().Where(EsFinal).Select(e => e.ABd()).ToArray();

    public static string Texto(this EstadoCaso estado) => estado switch
    {
        EstadoCaso.Recibida => "Recibida",
        EstadoCaso.EnRevision => "En revisión",
        EstadoCaso.Asignada => "Asignada",
        EstadoCaso.Programada => "Programada",
        EstadoCaso.EnAtencion => "En atención",
        EstadoCaso.PendienteValidacion => "Pendiente de validación",
        EstadoCaso.Cerrada => "Cerrada",
        EstadoCaso.Rechazada => "Rechazada",
        EstadoCaso.Duplicada => "Duplicada",
        EstadoCaso.Derivada => "Derivada a otra entidad",
        _ => estado.ToString(),
    };
}
