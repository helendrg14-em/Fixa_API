namespace Fixa.Api.Modelos;

public static class Coordenadas
{
    public static bool SonValidas(double? latitud, double? longitud) =>
        latitud is double lat && double.IsFinite(lat) && lat is >= -90 and <= 90
        && longitud is double lon && double.IsFinite(lon) && lon is >= -180 and <= 180;
}
