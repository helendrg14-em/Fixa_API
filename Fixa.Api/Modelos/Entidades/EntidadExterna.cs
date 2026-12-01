using System;
using System.Collections.Generic;

namespace Fixa.Api.Modelos.Entidades;

public partial class EntidadExterna
{
    public long Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Contacto { get; set; }

    public virtual ICollection<Derivacion> Derivaciones { get; set; } = new List<Derivacion>();
}
