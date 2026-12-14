using System;
using System.Collections.Generic;

namespace SIGE.Models;

public partial class proveedore
{
    public int id { get; set; }

    public string nombre { get; set; } = null!;

    public string rubro { get; set; } = null!;

    public string? telefono { get; set; }

    public string? email { get; set; }

    public string? direccion { get; set; }

    public string? observaciones { get; set; }

    public bool? activo { get; set; }

    public DateTime? fecha_registro { get; set; }

    public virtual ICollection<asignaciones_mantenimiento> asignaciones_mantenimientos { get; set; } = new List<asignaciones_mantenimiento>();

        public virtual ICollection<gastos_reale> gastos_reales { get; set; } = new List<gastos_reale>();
}