using Fixa.Api.Servicios.Fotos;

namespace Fixa.Api.Tests.Infraestructura;

public sealed class FotosFalsas : IAlmacenFotos
{
    public Task<FotoGuardada> GuardarAsync(Stream contenido, CancellationToken cancelacion) =>
        Task.FromResult(new FotoGuardada($"https://pruebas.fixa/{Guid.NewGuid():N}.webp", "prueba"));
}
