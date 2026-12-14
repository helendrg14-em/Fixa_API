using Fixa.Api.Modelos;

namespace Fixa.Api.Tests.Unitarias;

public sealed class MatrizTransicionesUnitarias
{
    [Fact]
    public void Solo_se_permiten_las_transiciones_de_la_maquina_de_estados_vigente()
    {
        var permitidas = new HashSet<(EstadoCaso, EstadoCaso)>
        {
            (EstadoCaso.Recibida, EstadoCaso.EnRevision),
            (EstadoCaso.EnRevision, EstadoCaso.Asignada),
            (EstadoCaso.EnRevision, EstadoCaso.Rechazada),
            (EstadoCaso.EnRevision, EstadoCaso.Duplicada),
            (EstadoCaso.Asignada, EstadoCaso.Programada),
            (EstadoCaso.Asignada, EstadoCaso.Derivada),
            (EstadoCaso.Programada, EstadoCaso.Programada),
            (EstadoCaso.Programada, EstadoCaso.EnAtencion),
            (EstadoCaso.EnAtencion, EstadoCaso.PendienteValidacion),
            (EstadoCaso.PendienteValidacion, EstadoCaso.Cerrada),
            (EstadoCaso.PendienteValidacion, EstadoCaso.EnAtencion),
            (EstadoCaso.Cerrada, EstadoCaso.Asignada),
        };

        foreach (var actual in Enum.GetValues<EstadoCaso>())
        foreach (var destino in Enum.GetValues<EstadoCaso>())
            Assert.True(actual.PuedePasarA(destino) == permitidas.Contains((actual, destino)),
                $"Transición inesperada: {actual} → {destino}.");
    }

    [Fact]
    public void Solo_los_estados_finales_se_excluyen_de_casos_abiertos()
    {
        Assert.Equal(new[] { "cerrada", "derivada", "duplicada", "rechazada" },
            EstadoCasoReglas.FinalesBd.Order().ToArray());

        foreach (var estado in Enum.GetValues<EstadoCaso>())
            Assert.Equal(EstadoCasoReglas.FinalesBd.Contains(estado.ABd()), estado.EsFinal());
    }
}
