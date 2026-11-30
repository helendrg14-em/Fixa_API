namespace Fixa.Api.Modelos;

public static class HoraBolivia
{
    private static readonly TimeZoneInfo zona = TimeZoneInfo.FindSystemTimeZoneById("America/La_Paz");

    public static DateTime Ahora() =>
        DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zona), DateTimeKind.Unspecified);

    public static DateOnly Hoy() => DateOnly.FromDateTime(Ahora());
}
