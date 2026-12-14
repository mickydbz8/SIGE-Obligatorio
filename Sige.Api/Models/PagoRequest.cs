namespace SIGE.Models;

public class PagoRequest
{
    public int? cuota_alquiler_id { get; set; }

    public int? gasto_comun_id { get; set; }

    public int usuario_id { get; set; }

    public decimal monto { get; set; }

    public DateTime fecha_pago { get; set; }

    public string comprobante_archivo { get; set; } = null!;
}