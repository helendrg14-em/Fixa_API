using System.Collections.Concurrent;
using Fixa.Api.Servicios.Fotos;

namespace Fixa.Api.Tests.Infraestructura;

public sealed class FotosFalsas : IAlmacenFotos
{
    public Func<CancellationToken, Task>? AntesDeGuardar { get; set; }
    public ConcurrentQueue<FotoGuardada> Guardadas { get; } = new();
    public ConcurrentQueue<string> Eliminadas { get; } = new();

    public async Task<FotoGuardada> GuardarAsync(Stream contenido, CancellationToken cancelacion)
    {
        if (AntesDeGuardar is { } antes)
            await antes(cancelacion);
        var foto = new FotoGuardada($"https://pruebas.fixa/{Guid.NewGuid():N}.webp", Guid.NewGuid().ToString("N"));
        Guardadas.Enqueue(foto);
        return foto;
    }

    public Task EliminarAsync(string publicId, CancellationToken cancelacion)
    {
        Eliminadas.Enqueue(publicId);
        return Task.CompletedTask;
    }
}
