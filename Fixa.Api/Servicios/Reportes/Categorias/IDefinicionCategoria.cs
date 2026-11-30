namespace Fixa.Api.Servicios.Reportes.Categorias;

public interface IDefinicionCategoria
{
    IReadOnlyDictionary<string, string> Tipos();

    IEnumerable<string> ValidarPropios(DatosReporte datos);
}