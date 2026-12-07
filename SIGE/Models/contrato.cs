using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class contrato
{
    public int id { get; set; }

    public int unidad_id { get; set; }

    public DateTime fecha_inicio { get; set; }

    public DateTime fecha_fin { get; set; }

    public decimal alquiler_mensual { get; set; }

    public string tipo_garantia { get; set; } = null!;

    public string? estado { get; set; }

    public DateTime? fecha_creacion { get; set; }

    public int? unidad_activa_id { get; set; }

    public virtual ICollection<contrato_usuario> contrato_usuarios { get; set; } = new List<contrato_usuario>();

    public virtual ICollection<cuotas_alquiler> cuotas_alquilers { get; set; } = new List<cuotas_alquiler>();

    public virtual ICollection<documento> documentos { get; set; } = new List<documento>();

    public virtual unidade unidad { get; set; } = null!;
}
