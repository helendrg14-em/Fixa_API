namespace Fixa.Api.Seguridad;

public static class VerificadorClave
{
    public const int Costo = 12;

    public const int CostoClaveVecino = 10;

    private static readonly Dictionary<int, string> hashesDeRelleno = new[] { Costo, CostoClaveVecino }
        .ToDictionary(costo => costo, costo => BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString(), costo));

    public static string Hash(string valor, int costo = Costo) => BCrypt.Net.BCrypt.HashPassword(valor, costo);

    public static bool Verificar(string valor, string? hash, int costo = Costo)
    {
        var valida = BCrypt.Net.BCrypt.Verify(valor, hash ?? hashesDeRelleno[costo]);
        return hash is not null && valida;
    }
}
