using Fixa.Api.Dtos;
using Fixa.Api.Tests.Infraestructura;

namespace Fixa.Api.Tests.Registro;

public sealed class CategoriasDisponiblesPruebas(EntornoPruebas entorno) : PruebaApi(entorno)
{
    [Fact]
    public async Task Cada_categoria_dice_que_unidad_la_atiende()
    {
        var categorias = await Anonimo().GetFromJsonAsync<List<CategoriaSalida>>("/api/v1/publico/categorias");

        Assert.NotEmpty(categorias!);
        Assert.All(categorias!, categoria => Assert.False(string.IsNullOrWhiteSpace(categoria.Unidad)));
    }

    [Fact]
    public async Task Categoria_inactiva_no_se_ofrece_en_catalogo_tipos_o_mensajes()
    {
        var reporte = await RegistrarReporteAsync();
        using var supervisor = await ComoAsync(Usuarios.SupervisorVialidad);
        using var cliente = Anonimo();

        try
        {
            await Entorno.EjecutarAsync("UPDATE categorias SET activa = false WHERE codigo = 'alumbrado'");
            var categorias = await cliente.GetFromJsonAsync<List<CategoriaSalida>>("/api/v1/publico/categorias");
            Assert.DoesNotContain(categorias!, c => c.Codigo == "alumbrado");
            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/api/v1/publico/categorias/alumbrado/tipos")).StatusCode);

            var respuesta = await supervisor.PatchAsJsonAsync($"/api/v1/panel/casos/{reporte.CasoId}/categoria",
                new { categoria = "drenaje", motivo = "Categoría de prueba." });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
            var mensaje = (await respuesta.Content.ReadFromJsonAsync<Dictionary<string, object>>())!["title"].ToString();
            Assert.Contains("bache", mensaje);
            Assert.Contains("residuos", mensaje);
            Assert.DoesNotContain("alumbrado", mensaje);
            Assert.Equal("recibida", await EstadoAsync(reporte.CasoId));
        }
        finally
        {
            await Entorno.EjecutarAsync("UPDATE categorias SET activa = true WHERE codigo = 'alumbrado'");
        }
    }
}
