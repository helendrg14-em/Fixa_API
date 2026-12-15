using Fixa.Api.Configuracion;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Fotos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Tests.Unitarias;

public sealed class ReglasUnitarias
{
    [Fact]
    public void Conserva_el_plazo_maximo_de_fotos_y_turnos_del_alcance()
    {
        using var servicios = Servicios();
        var reglas = servicios.GetRequiredService<IOptions<ReglasOptions>>().Value;
        Assert.Equal(15, reglas.DiasParaRevision);
        Assert.Equal(3, reglas.MaximoFotos);
        Assert.Equal(new[] { "Mañana", "Tarde" }, servicios.GetRequiredService<IOptions<CuadrillasOptions>>().Value.Turnos);
    }

    [Fact]
    public void La_lista_explicita_de_turnos_no_se_duplica_al_cargar_appsettings()
    {
        using var servicios = Servicios(new()
        {
            ["Cuadrillas:Turnos:0"] = "Mañana",
            ["Cuadrillas:Turnos:1"] = "Tarde",
        });
        Assert.Equal(new[] { "Mañana", "Tarde" }, servicios.GetRequiredService<IOptions<CuadrillasOptions>>().Value.Turnos);
    }

    [Theory]
    [InlineData("Reglas:DiasParaRevision", "91")]
    [InlineData("Reglas:DiasParaRevision", "0")]
    [InlineData("Reglas:MaximoFotos", "11")]
    [InlineData("Reglas:MaximoMegasPorFoto", "0")]
    [InlineData("Cuadrillas:Turnos:0", "Noche")]
    public void Una_configuracion_fuera_de_rango_no_deja_arrancar_la_api(string clave, string valor)
    {
        using var servicios = Servicios(new() { [clave] = valor });
        if (clave.StartsWith("Reglas:", StringComparison.Ordinal))
            Assert.Throws<OptionsValidationException>(() => servicios.GetRequiredService<IOptions<ReglasOptions>>().Value);
        else
            Assert.Throws<OptionsValidationException>(() => servicios.GetRequiredService<IOptions<CuadrillasOptions>>().Value);
    }

    [Fact]
    public void Las_reglas_se_pueden_cambiar_desde_la_configuracion()
    {
        using var servicios = Servicios(new() { ["Reglas:DiasParaRevision"] = "30", ["Reglas:MaximoFotos"] = "5" });
        var reglas = servicios.GetRequiredService<IOptions<ReglasOptions>>().Value;
        Assert.Equal(30, reglas.DiasParaRevision);
        Assert.Equal(5, reglas.MaximoFotos);
    }

    [Fact]
    public void Validador_de_fotos_aplica_el_limite_y_la_obligatoriedad_vigentes()
    {
        var validador = new ValidadorFoto(Options.Create(new ReglasOptions()));
        IFormFile Foto()
        {
            byte[] bytes = [0xFF, 0xD8, 0xFF, 0xE0];
            return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "fotos", "prueba.jpg");
        }

        validador.Validar([Foto(), Foto(), Foto()], obligatoria: true);
        validador.Validar([], obligatoria: false);
        Assert.Throws<ReglaNegocioException>(() => validador.Validar([Foto(), Foto(), Foto(), Foto()], obligatoria: true));
        Assert.Throws<ReglaNegocioException>(() => validador.Validar([], obligatoria: true));
    }

    private static ServiceProvider Servicios(Dictionary<string, string?>? valores = null)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(valores ?? []).Build();
        var servicios = new ServiceCollection();
        ReglasOptions.Registrar(servicios, config);
        CuadrillasOptions.Registrar(servicios, config);
        return servicios.BuildServiceProvider();
    }
}
