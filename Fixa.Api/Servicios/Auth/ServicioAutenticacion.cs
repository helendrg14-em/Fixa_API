using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Fixa.Api.Configuracion;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Seguridad;
using Microsoft.IdentityModel.Tokens;

namespace Fixa.Api.Servicios.Auth;

public sealed class ServicioAutenticacion
{
    private static readonly Lazy<ServicioAutenticacion> instancia = new(() => new ServicioAutenticacion());

    public static ServicioAutenticacion Instancia => instancia.Value;

    private TimeSpan duracionSesion;
    private SymmetricSecurityKey? clave;
    private VerificadorClave? verificador;

    private ServicioAutenticacion() { }

    public void Configurar(string? claveSecreta, JwtOptions opciones, VerificadorClave claves)
    {
        if (claveSecreta is null || Encoding.UTF8.GetByteCount(claveSecreta) < 32)
            throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres.");
        if (opciones.DuracionMinutos is < 1 or > 15)
            throw new InvalidOperationException("Jwt:DuracionMinutos debe estar entre 1 y 15.");
        clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
        duracionSesion = TimeSpan.FromMinutes(opciones.DuracionMinutos);
        verificador = claves;
    }

    public SymmetricSecurityKey Clave =>
        clave ?? throw new InvalidOperationException("Falta configurar Jwt:Clave.");

    public TokenValidationParameters ParametrosValidacion() => new()
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        RequireSignedTokens = true,
        ValidateLifetime = true,
        IssuerSigningKey = Clave,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        RequireExpirationTime = true,
        ClockSkew = TimeSpan.Zero,
    };

    public string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();

    public bool Credenciales(Usuario? usuario, string password) =>
        (verificador ?? throw new InvalidOperationException("Falta configurar la autenticación."))
            .VerificarInstitucional(password, usuario?.PasswordHash);

    public bool PuedeEntrar(Usuario usuario) =>
        usuario.Activo
        && !usuario.DebeRegistrarPassword
        && usuario.Rol is Roles.Administrador or Roles.Supervisor or Roles.Tecnico;

    public bool RolVigente(ClaimsPrincipal principal, Usuario usuario)
    {
        var roles = principal.FindAll(ClaimTypes.Role).Take(2).ToArray();
        return PuedeEntrar(usuario)
            && roles is { Length: 1 }
            && string.Equals(roles[0].Value, usuario.Rol, StringComparison.Ordinal);
    }

    public (string Token, DateTime Expira) CrearToken(Usuario usuario)
    {
        var expira = DateTime.UtcNow.Add(duracionSesion);
        var datos = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim(ClaimTypes.Name, $"{usuario.Nombres} {usuario.Apellidos}"),
        };
        var token = new JwtSecurityToken(
            claims: datos,
            expires: expira,
            signingCredentials: new SigningCredentials(Clave, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expira);
    }

    public bool TryIdUsuario(ClaimsPrincipal? principal, out long id)
    {
        id = 0;
        var identificadores = principal?.Claims
            .Where(c => c.Type is ClaimTypes.NameIdentifier or JwtRegisteredClaimNames.Sub)
            .Take(2).ToArray();
        return identificadores is { Length: 1 }
            && long.TryParse(identificadores[0].Value, NumberStyles.None, CultureInfo.InvariantCulture, out id)
            && id > 0;
    }

    public long IdUsuario(ClaimsPrincipal principal) =>
        TryIdUsuario(principal, out var id) ? id : throw new IdentidadTokenInvalidaException();
}
