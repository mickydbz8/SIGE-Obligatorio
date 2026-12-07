using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace SIGE.Models;

public partial class documento
{
    public int id { get; set; }

    public int contrato_id { get; set; }

    public string tipo { get; set; } = null!;

    public string nombre_archivo { get; set; } = null!;

    public string ruta_archivo { get; set; } = null!;

    public string? descripcion { get; set; }

    public DateTime? fecha_carga { get; set; }

    public virtual contrato contrato { get; set; } = null!;
}
