using Fixa.Api.Configuracion;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Tests.Unitarias;

public sealed class PaginacionUnitarias
{
    [Fact]
    public void Los_valores_por_defecto_conservan_los_limites_originales()
    {
        var opciones = Resolver();
        Assert.Equal(20, opciones.TamanoPaginaCasos);
        Assert.Equal(10, opciones.MaximoCercanosPublico);
        Assert.Equal(200, opciones.MaximoNotificaciones);
        Assert.Equal(30, opciones.DiasIndicadoresPorDefecto);
        Assert.Equal(366, opciones.DiasIndicadoresMaximo);
        Assert.Equal(5000, opciones.MaximoPuntosMapa);
    }

    [Theory]
    [InlineData("TamanoPaginaCasos", "0")]
    [InlineData("TamanoPaginaCasos", "101")]
    [InlineData("MaximoCercanosPublico", "-1")]
    [InlineData("MaximoNotificaciones", "1001")]
    [InlineData("DiasIndicadoresMaximo", "10")]
    [InlineData("DiasIndicadoresMaximo", "367")]
    [InlineData("MaximoPuntosMapa", "5001")]
    public void Configuraciones_invalidas_son_rechazadas(string clave, string valor) =>
        Assert.Throws<OptionsValidationException>(() => Resolver(new Dictionary<string, string?> { [$"Paginacion:{clave}"] = valor }));

    [Fact]
    public void Configuracion_segura_se_aplica()
    {
        var opciones = Resolver(new Dictionary<string, string?>
        {
            ["Paginacion:TamanoPaginaCasos"] = "5",
            ["Paginacion:DiasIndicadoresPorDefecto"] = "15",
            ["Paginacion:DiasIndicadoresMaximo"] = "90",
        });

        Assert.Equal(5, opciones.TamanoPaginaCasos);
        Assert.Equal(15, opciones.DiasIndicadoresPorDefecto);
        Assert.Equal(90, opciones.DiasIndicadoresMaximo);
    }

    private static PaginacionOptions Resolver(Dictionary<string, string?>? valores = null)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(valores ?? []).Build();
        using var servicios = PaginacionOptions.Registrar(new ServiceCollection(), config).BuildServiceProvider();
        return servicios.GetRequiredService<IOptions<PaginacionOptions>>().Value;
    }
}
