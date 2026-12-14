using Fixa.Api.Modelos;

namespace Fixa.Api.Tests.Unitarias;

public sealed class ValoresBdUnitarias
{
    [Theory]
    [InlineData("recibida, en_revision")]
    [InlineData("recibida,en_revision")]
    [InlineData("asignada, programada")]
    [InlineData("1")]
    public void No_se_interpretan_combinaciones_ni_numeros_como_un_estado(string texto) =>
        Assert.False(ValoresBd.TryDesdeBd<EstadoCaso>(texto, out _));

    [Theory]
    [InlineData("bache, alumbrado")]
    [InlineData("alumbrado,residuos")]
    [InlineData("0")]
    public void No_se_interpretan_combinaciones_ni_numeros_como_una_categoria(string texto) =>
        Assert.False(ValoresBd.TryDesdeBd<CodigoCategoria>(texto, out _));

    [Theory]
    [InlineData("en_revision", EstadoCaso.EnRevision)]
    [InlineData("EN_REVISION", EstadoCaso.EnRevision)]
    [InlineData("EnRevision", EstadoCaso.EnRevision)]
    [InlineData("  asignada  ", EstadoCaso.Asignada)]
    public void Se_conserva_la_lectura_de_valores_existentes(string texto, EstadoCaso esperado)
    {
        Assert.True(ValoresBd.TryDesdeBd<EstadoCaso>(texto, out var estado));
        Assert.Equal(esperado, estado);
    }
}
