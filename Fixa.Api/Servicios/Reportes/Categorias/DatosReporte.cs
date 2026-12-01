namespace Fixa.Api.Servicios.Reportes.Categorias;

public record DatosReporte(
    double? Latitud,
    double? Longitud,
    string? TipoIncidencia,
    string? Descripcion,
    int? NumeroLuminarias,
    string? CodigoAvisoCobranza);