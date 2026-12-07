using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace SIGE.Models;

public partial class contrato_usuario
{
    public int id { get; set; }

    public int contrato_id { get; set; }

    public int usuario_id { get; set; }

    public virtual contrato contrato { get; set; } = null!;

    public virtual usuario usuario { get; set; } = null!;
}
