using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class historial_accione
{
    public int id { get; set; }

    public int usuario_id { get; set; }

    public string entidad { get; set; } = null!;

    public int entidad_id { get; set; }

    public string accion { get; set; } = null!;

    public string? descripcion { get; set; }

    public DateTime? fecha_accion { get; set; }

    public virtual usuario usuario { get; set; } = null!;
}
