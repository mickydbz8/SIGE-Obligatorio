using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;


namespace SIGE.Models;

public partial class obligaciones_gastos_comune
{
    public int id { get; set; }

    public int unidad_id { get; set; }

    public DateTime periodo { get; set; }

    public decimal monto { get; set; }

    public DateTime fecha_vencimiento { get; set; }

    public string? estado { get; set; }

    public DateTime? fecha_creacion { get; set; }

    public int configuracion_id { get; set; }

    [JsonIgnore]
    public virtual configuracion_gastos_comune configuracion { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<pago> pagos { get; set; } = new List<pago>();

    [JsonIgnore]
    public virtual unidade unidad { get; set; } = null!;
}
