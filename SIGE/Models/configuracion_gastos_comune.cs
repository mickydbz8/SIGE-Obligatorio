using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SIGE.Models;

public partial class configuracion_gastos_comune
{
    public int id { get; set; }

    public DateTime periodo { get; set; }

    public decimal monto_mensual { get; set; }

    public DateTime fecha_vencimiento { get; set; }

    public int administrador_id { get; set; }

    public DateTime? fecha_creacion { get; set; }

    [JsonIgnore]
    public virtual usuario administrador { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<obligaciones_gastos_comune> obligaciones_gastos_comunes { get; set; } = new List<obligaciones_gastos_comune>();
}