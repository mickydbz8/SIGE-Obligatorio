using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class asignaciones_mantenimiento
{
    public int id { get; set; }

    public int solicitud_id { get; set; }

    public int proveedor_id { get; set; }

    public int administrador_id { get; set; }

    public DateTime? fecha_asignacion { get; set; }

    public DateTime? fecha_inicio { get; set; }

    public DateTime? fecha_fin { get; set; }

    public decimal? costo { get; set; }

    public string? resultado { get; set; }

    public string? factura_archivo { get; set; }

    public string? estado { get; set; }

    public virtual usuario administrador { get; set; } = null!;

    public virtual proveedore proveedor { get; set; } = null!;

    public virtual solicitudes_mantenimiento solicitud { get; set; } = null!;
}
