namespace Fixa.Api.Modelos;

public sealed class IdentidadTokenInvalidaException() : Exception("Identidad del token no válida.");

public sealed class ConflictoUnicidadException(string mensaje) : Exception(mensaje);

public sealed class ReglaNegocioException(string mensaje) : Exception(mensaje);

public sealed class NoEncontradoException(string mensaje = "No se encontró el recurso.") : Exception(mensaje);

public sealed class AccesoVecinoDenegadoException() : Exception(Mensaje)
{
    public const string Mensaje = "Código o clave incorrectos.";
}
