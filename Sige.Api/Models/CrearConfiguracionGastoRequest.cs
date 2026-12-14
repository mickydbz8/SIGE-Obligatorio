namespace SIGE.Api.Models;

public class CrearConfiguracionGastoRequest
{
    public DateTime periodo { get; set; }
    public decimal monto_mensual { get; set; }
    public DateTime fecha_vencimiento { get; set; }
    public int administrador_id { get; set; }
}