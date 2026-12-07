using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace SIGE.Models;

public partial class cuotas_alquiler
{
    public int id { get; set; }

    public int contrato_id { get; set; }

    public DateTime periodo { get; set; }

    public decimal monto { get; set; }

    public DateTime fecha_vencimiento { get; set; }

    public string? estado { get; set; }

    public DateTime? fecha_creacion { get; set; }

    public virtual contrato contrato { get; set; } = null!;

    public virtual ICollection<pago> pagos { get; set; } = new List<pago>();
}
