using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class notificacione
{
    public int id { get; set; }

    public int usuario_id { get; set; }

    public string titulo { get; set; } = null!;

    public string mensaje { get; set; } = null!;

    public string tipo { get; set; } = null!;

    public bool? leida { get; set; }

    public DateTime? fecha_creacion { get; set; }

    public DateTime? fecha_lectura { get; set; }

    public virtual usuario usuario { get; set; } = null!;
}
