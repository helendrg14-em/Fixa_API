namespace Fixa.Api.Modelos.Entidades;

public partial class PlantillaNotificacion
{
    public long Id { get; set; }

    public string Estado { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public string Cuerpo { get; set; } = null!;

    public bool Activa { get; set; }

    public DateTime FechaActualizacion { get; set; }
}
