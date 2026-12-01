namespace Fixa.Api.Servicios.Fotos;

public record FotoGuardada(string Url, string PublicId);

public interface IAlmacenFotos
{
    Task<FotoGuardada> GuardarAsync(Stream contenido, CancellationToken cancelacion);

    Task EliminarAsync(string publicId, CancellationToken cancelacion);
}
