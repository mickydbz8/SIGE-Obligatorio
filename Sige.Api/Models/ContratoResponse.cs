
namespace SIGE.Models;

public class ContratoResponse
{
    public int id { get; set; }
    public int unidad_id { get; set; }

    public object? numero_unidad { get; set; }
    public object? piso { get; set; }

    public DateTime fecha_inicio { get; set; }
    public DateTime fecha_fin { get; set; }

    public decimal alquiler_mensual { get; set; }
    public string tipo_garantia { get; set; } = "";
    public string estado { get; set; } = "";

    public DateTime? fecha_creacion { get; set; }

    public List<ContratoInquilinoResponse> inquilinos { get; set; } = new();
}

public class ContratoInquilinoResponse
{
    public int usuario_id { get; set; }

    public string nombre { get; set; } = "";
    public string apellido { get; set; } = "";
    public string email { get; set; } = "";

    public bool activo { get; set; }
    public DateTime? fecha_baja { get; set; }
}
