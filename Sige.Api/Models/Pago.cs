using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class pago
{
    public int id { get; set; }

    public int? cuota_alquiler_id { get; set; }

    public int? gasto_comun_id { get; set; }

    public int usuario_id { get; set; }

    public decimal monto { get; set; }

    public DateTime fecha_pago { get; set; }

    public string comprobante_archivo { get; set; } = null!;

    public string? estado { get; set; }

    public int? administrador_id { get; set; }

    public string? motivo_rechazo { get; set; }

    public DateTime? fecha_registro { get; set; }

    public DateTime? fecha_revision { get; set; }

    public virtual usuario? administrador { get; set; }

    public virtual cuotas_alquiler? cuota_alquiler { get; set; }

    public virtual obligaciones_gastos_comune? gasto_comun { get; set; }

    public virtual usuario usuario { get; set; } = null!;
}
