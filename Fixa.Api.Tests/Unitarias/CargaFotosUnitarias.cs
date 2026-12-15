using Fixa.Api.Servicios.Fotos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Fixa.Api.Tests.Unitarias;

public sealed class CargaFotosUnitarias
{
    [Fact]
    public async Task Si_falla_la_segunda_subida_descarta_solo_la_primera()
    {
        var almacen = new AlmacenPrueba(fallaEn: 2);
        var carga = new CargaFotos(almacen, NullLogger<CargaFotos>.Instance);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            carga.GuardarAsync([Foto(), Foto()], CancellationToken.None));

        Assert.Equal("Fallo de subida.", error.Message);
        Assert.Equal(new[] { "foto-1" }, almacen.Eliminadas);
    }

    [Fact]
    public async Task Subidas_exitosas_no_se_borran_hasta_que_la_operacion_las_descarta()
    {
        var almacen = new AlmacenPrueba();
        var carga = new CargaFotos(almacen, NullLogger<CargaFotos>.Instance);
        var guardadas = await carga.GuardarAsync([Foto(), Foto()], CancellationToken.None);

        Assert.Equal(2, guardadas.Count);
        Assert.Empty(almacen.Eliminadas);
        await carga.DescartarAsync(guardadas);
        Assert.Equal(new[] { "foto-1", "foto-2" }, almacen.Eliminadas);
    }

    [Fact]
    public async Task La_limpieza_continua_si_el_servicio_externo_rechaza_una_foto()
    {
        var almacen = new AlmacenPrueba(fallaAlEliminar: true);
        var carga = new CargaFotos(almacen, NullLogger<CargaFotos>.Instance);
        var guardadas = await carga.GuardarAsync([Foto(), Foto()], CancellationToken.None);

        await carga.DescartarAsync(guardadas);

        Assert.Equal(new[] { "foto-1", "foto-2" }, almacen.Eliminadas);
    }

    private static IFormFile Foto()
    {
        byte[] bytes = [0xFF, 0xD8, 0xFF, 0xE0];
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "fotos", "prueba.jpg");
    }

    private sealed class AlmacenPrueba(int fallaEn = 0, bool fallaAlEliminar = false) : IAlmacenFotos
    {
        private int cantidad;
        public List<string> Eliminadas { get; } = [];

        public Task<FotoGuardada> GuardarAsync(Stream contenido, CancellationToken cancelacion)
        {
            cantidad++;
            if (cantidad == fallaEn)
                throw new InvalidOperationException("Fallo de subida.");
            return Task.FromResult(new FotoGuardada($"https://pruebas.fixa/{cantidad}.webp", $"foto-{cantidad}"));
        }

        public Task EliminarAsync(string publicId, CancellationToken cancelacion)
        {
            Eliminadas.Add(publicId);
            if (fallaAlEliminar && publicId == "foto-1")
                throw new InvalidOperationException("Fallo de limpieza.");
            return Task.CompletedTask;
        }
    }
}
