using System.Collections.Concurrent;
using Fixa.Api.Configuracion;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Seguridad;

public sealed class VerificadorClave(IOptions<SeguridadOptions> seguridad)
{
    private readonly SeguridadOptions opciones = seguridad.Value;
    private static readonly ConcurrentDictionary<int, Lazy<string>> hashesDeRelleno = new();

    public static string Hash(string valor, int costo) => BCrypt.Net.BCrypt.HashPassword(valor, costo);

    public string HashVecino(string valor) => Hash(valor, opciones.CostoClaveVecino);

    public bool VerificarInstitucional(string valor, string? hash) => Verificar(valor, hash, opciones.CostoBcrypt);

    public bool VerificarVecino(string valor, string? hash) => Verificar(valor, hash, opciones.CostoClaveVecino);

    public void PrepararRellenos()
    {
        _ = Relleno(opciones.CostoBcrypt);
        _ = Relleno(opciones.CostoClaveVecino);
    }

    private static string Relleno(int costo) => hashesDeRelleno.GetOrAdd(costo,
        c => new Lazy<string>(() => Hash(Guid.NewGuid().ToString(), c))).Value;

    private static bool Verificar(string valor, string? hash, int costo)
    {
        var valida = BCrypt.Net.BCrypt.Verify(valor, hash ?? Relleno(costo));
        return hash is not null && valida;
    }
}
