using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class solicitudes_mantenimiento
{
    public int id { get; set; }

    public int usuario_id { get; set; }

    public int? unidad_id { get; set; }

    public string ubicacion { get; set; } = null!;

    public string categoria { get; set; } = null!;

    public string descripcion { get; set; } = null!;

    public string? prioridad { get; set; }

    public string? estado { get; set; }

    public DateTime? fecha_solicitud { get; set; }

    public DateTime? fecha_resolucion { get; set; }

    public virtual ICollection<asignaciones_mantenimiento> asignaciones_mantenimientos { get; set; } = new List<asignaciones_mantenimiento>();

    public virtual unidade? unidad { get; set; }

    public virtual usuario usuario { get; set; } = null!;
}
