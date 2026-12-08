namespace SIGE.Models;

public class ContratoResponse
{
    public int id { get; set; }
    public int unidad_id { get; set; }
    public string numero_unidad { get; set; } = string.Empty;
    public int piso { get; set; }

    public DateTime fecha_inicio { get; set; }
    public DateTime fecha_fin { get; set; }
    public decimal alquiler_mensual { get; set; }
    public string tipo_garantia { get; set; } = string.Empty;
    public string? estado { get; set; }
    public DateTime? fecha_creacion { get; set; }

    public List<ContratoInquilinoResponse> inquilinos { get; set; } = new();
}

public class ContratoInquilinoResponse
{
    public int usuario_id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public bool activo { get; set; }
    public DateTime? fecha_baja { get; set; }
}