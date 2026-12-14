namespace Fixa.Api.Servicios.Fotos;

public sealed class CargaFotos(IAlmacenFotos almacen, ILogger<CargaFotos> log)
{
    public async Task<List<FotoGuardada>> GuardarAsync(IReadOnlyCollection<IFormFile> fotos, CancellationToken cancelacion)
    {
        var guardadas = new List<FotoGuardada>();
        try
        {
            foreach (var foto in fotos)
            {
                await using var contenido = foto.OpenReadStream();
                guardadas.Add(await almacen.GuardarAsync(contenido, cancelacion));
            }
            return guardadas;
        }
        catch
        {
            await DescartarAsync(guardadas);
            throw;
        }
    }

    public async Task DescartarAsync(IEnumerable<FotoGuardada> fotos)
    {
        foreach (var foto in fotos)
        {
            try
            {
                // La compensación no depende de que el cliente mantenga abierta la petición.
                await almacen.EliminarAsync(foto.PublicId, CancellationToken.None);
            }
            catch (Exception error)
            {
                log.LogError(error, "No se pudo descartar la foto no persistida {PublicId}", foto.PublicId);
            }
        }
    }
}
