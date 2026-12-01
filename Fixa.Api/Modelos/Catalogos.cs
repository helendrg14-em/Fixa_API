namespace Fixa.Api.Modelos;

public enum Prioridad { Critica, Alta, Media, Baja }

public enum CanalOrigen { AppMovil, Web, Telefono, Presencial }

public enum TipoUsuario { Administrador, Supervisor, Tecnico, Operador }

public enum TipoEvento { Registro, CambioEstado, Priorizacion, Programacion, Derivacion, Validacion, Vinculacion, Intervencion, Reasignacion, Revision, Vencimiento, Apoyo, Conformidad, Eliminacion }

public enum TipoEvidencia { Fotografia, ActaTecnica }

public enum EstadoResolucion { Pendiente, Aprobada, Rechazada }

public enum CanalNotificacion { Push, Correo }

public enum EstadoEntrega { Pendiente, Enviada, NoEntregada }

public static class Roles
{
    public const string Administrador = "administrador";
    public const string Supervisor = "supervisor";
    public const string Tecnico = "tecnico";
}
