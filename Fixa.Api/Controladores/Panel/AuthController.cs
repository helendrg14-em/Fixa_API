using System.Security.Claims;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Route("api/v1/panel/auth")]
public class AuthController(FixaDbContext db) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting(Limites.Login)]
    [HttpPost("login")]
    [ProducesResponseType<RespuestaLogin>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [EndpointSummary("Iniciar sesión y recibir el token")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(SolicitudLogin solicitud)
    {
        var auth = ServicioAutenticacion.Instancia;
        var correo = auth.NormalizarCorreo(solicitud.Correo);
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);

        if (!auth.Credenciales(usuario, solicitud.Password) || !auth.PuedeEntrar(usuario!))
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Correo o contraseña incorrectos, o cuenta sin acceso.");

        usuario!.UltimoAcceso = HoraBolivia.Ahora();
        await db.SaveChangesAsync();

        var (token, expira) = auth.CrearToken(usuario);
        return Ok(new RespuestaLogin(token, expira, usuario.Rol, $"{usuario.Nombres} {usuario.Apellidos}"));
    }

    [HttpGet("yo")]
    [EndpointSummary("Consultar la cuenta del token")]
    [ProducesResponseType<UsuarioActual>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public ActionResult<UsuarioActual> Yo() => new UsuarioActual(
        ServicioAutenticacion.Instancia.IdUsuario(User),
        User.Identity?.Name,
        User.FindFirstValue(ClaimTypes.Role));
}
