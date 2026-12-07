using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class mascota
{
    public int id { get; set; }

    public int unidad_id { get; set; }

    public int usuario_id { get; set; }

    public string nombre { get; set; } = null!;

    public string especie { get; set; } = null!;

    public string? raza { get; set; }

    public string? observaciones { get; set; }

    public bool? activa { get; set; }

    public DateTime? fecha_registro { get; set; }

    public virtual unidade unidad { get; set; } = null!;

    public virtual usuario usuario { get; set; } = null!;
}
