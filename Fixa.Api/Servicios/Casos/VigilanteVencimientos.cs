namespace Fixa.Api.Servicios.Casos;

public sealed class VigilanteVencimientos(IServiceScopeFactory alcances, IConfiguration configuracion, ILogger<VigilanteVencimientos> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken detener)
    {
        var minutos = Math.Max(1, configuracion.GetValue("Vencimientos:Minutos", 15));
        using var reloj = new PeriodicTimer(TimeSpan.FromMinutes(minutos));
        do
        {
            try
            {
                await using var alcance = alcances.CreateAsyncScope();
                var marcados = await alcance.ServiceProvider.GetRequiredService<ControlVencimientos>().MarcarAsync(detener);
                if (marcados > 0)
                    log.LogInformation("Se marcaron {Cantidad} casos como vencidos.", marcados);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                log.LogError(error, "No se pudieron revisar los vencimientos.");
            }
        }
        while (await reloj.WaitForNextTickAsync(detener));
    }
}
