using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class gastos_reale
{
    public int id { get; set; }

    public int? proveedor_id { get; set; }

    public int administrador_id { get; set; }

    public string categoria { get; set; } = null!;

    public string descripcion { get; set; } = null!;

    public DateTime fecha_gasto { get; set; }

    public DateTime periodo { get; set; }

    public decimal monto { get; set; }

    public string? comprobante_archivo { get; set; }

    public DateTime? fecha_registro { get; set; }

    public virtual usuario administrador { get; set; } = null!;

    public virtual proveedore? proveedor { get; set; }
}
