using Fixa.Api.Configuracion;
using Fixa.Api.Modelos;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Servicios.Fotos;

public sealed class ValidadorFoto(IOptions<ReglasOptions> reglas)
{
    private static readonly byte[][] firmas =
    [
        [0xFF, 0xD8, 0xFF],
        [0x89, 0x50, 0x4E, 0x47],
    ];

    public void Validar(IReadOnlyCollection<IFormFile> fotos, bool obligatoria)
    {
        var maximoFotos = reglas.Value.MaximoFotos;
        var maximoMegas = reglas.Value.MaximoMegasPorFoto;
        var maximoBytes = maximoMegas * 1024L * 1024L;
        if (obligatoria && fotos.Count == 0)
            throw new ReglaNegocioException("Agrega al menos una foto.");
        if (fotos.Count > maximoFotos)
            throw new ReglaNegocioException($"Puedes enviar como máximo {maximoFotos} fotos.");

        foreach (var foto in fotos)
        {
            if (foto.Length == 0 || foto.Length > maximoBytes)
                throw new ReglaNegocioException($"Cada foto debe pesar como máximo {maximoMegas} MB.");
            if (!EsImagen(foto))
                throw new ReglaNegocioException("Solo se aceptan fotos JPG, PNG o WebP.");
        }
    }

    private static bool EsImagen(IFormFile foto)
    {
        Span<byte> cabecera = stackalloc byte[12];
        using var flujo = foto.OpenReadStream();
        var leidos = flujo.ReadAtLeast(cabecera, cabecera.Length, throwOnEndOfStream: false);
        var inicio = cabecera[..leidos];

        if (leidos == 12 && inicio[..4].SequenceEqual("RIFF"u8) && inicio[8..12].SequenceEqual("WEBP"u8))
            return true;
        foreach (var firma in firmas)
            if (inicio.StartsWith(firma))
                return true;
        return false;
    }
}
