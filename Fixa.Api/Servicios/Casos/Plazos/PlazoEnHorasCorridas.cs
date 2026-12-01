namespace Fixa.Api.Servicios.Casos.Plazos;

public sealed class PlazoEnHorasCorridas(int horas) : IEstrategiaPlazo
{
    public Task<DateTime> FechaObjetivoAsync(DateTime inicio, CancellationToken cancelacion) =>
        Task.FromResult(inicio.AddHours(horas));
}
