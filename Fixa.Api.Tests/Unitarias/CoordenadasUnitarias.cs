using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Reportes.Categorias;

namespace Fixa.Api.Tests.Unitarias;

public sealed class CoordenadasUnitarias
{
    [Theory]
    [InlineData(null, -63.18)]
    [InlineData(-17.78, null)]
    [InlineData(double.NaN, -63.18)]
    [InlineData(-17.78, double.NaN)]
    [InlineData(double.PositiveInfinity, -63.18)]
    [InlineData(-17.78, double.NegativeInfinity)]
    [InlineData(91d, -63.18)]
    [InlineData(-17.78, -181d)]
    public void No_se_envian_coordenadas_invalidas_o_no_finitas_a_postgis(double? latitud, double? longitud)
    {
        Assert.False(Coordenadas.SonValidas(latitud, longitud));
        var errores = CreadorCategoria.Para(CodigoCategoria.Bache)
            .Validar(new DatosReporte(latitud, longitud, "bache", "Un bache en la avenida.", null, null));

        Assert.Contains(errores, e => e.Contains("Marca en el mapa", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(-17.78, -63.18)]
    [InlineData(-90d, 180d)]
    [InlineData(90d, -180d)]
    public void Coordenadas_dentro_del_rango_geografico_son_validas(double latitud, double longitud) =>
        Assert.True(Coordenadas.SonValidas(latitud, longitud));
}
