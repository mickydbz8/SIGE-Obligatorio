using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace SIGE.Models;

public partial class unidade
{
    public int id { get; set; }

    public string numero { get; set; } = null!;

    public int piso { get; set; }

    public string tipo { get; set; } = null!;

    public string? descripcion { get; set; }

    public bool? activa { get; set; }

    public virtual ICollection<contrato> contratos { get; set; } = new List<contrato>();

    public virtual ICollection<mascota> mascota { get; set; } = new List<mascota>();

    public virtual ICollection<obligaciones_gastos_comune> obligaciones_gastos_comunes { get; set; } = new List<obligaciones_gastos_comune>();

    public virtual ICollection<solicitudes_mantenimiento> solicitudes_mantenimientos { get; set; } = new List<solicitudes_mantenimiento>();
}
