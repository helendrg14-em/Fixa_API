namespace Fixa.Api.Servicios.Casos.Plazos;

public interface IEstrategiaPlazo
{
    Task<DateTime> FechaObjetivoAsync(DateTime inicio, CancellationToken cancelacion);
}
