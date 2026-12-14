
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class PagoService : IPagoService
{
    private readonly IPagoRepository _repository;

    public PagoService(IPagoRepository repository)
    {
        _repository = repository;
    }

    private PagoResponse MapearPago(pago pago)
    {
        return new PagoResponse
        {
            id = pago.id,
            cuota_alquiler_id = pago.cuota_alquiler_id,
            gasto_comun_id = pago.gasto_comun_id,

            usuario_id = pago.usuario_id,
            nombre_inquilino = pago.usuario.nombre,
            apellido_inquilino = pago.usuario.apellido,

            monto = pago.monto,
            fecha_pago = pago.fecha_pago,
            comprobante_archivo = pago.comprobante_archivo,

            estado = pago.estado,
            administrador_id = pago.administrador_id,
            motivo_rechazo = pago.motivo_rechazo,

            fecha_registro = pago.fecha_registro,
            fecha_revision = pago.fecha_revision
        };
    }

    public async Task<List<PagoResponse>> GetAllAsync()
    {
        var pagos = await _repository.GetAllAsync();

        return pagos.Select(MapearPago).ToList();
    }

    public async Task<PagoResponse?> GetByIdAsync(int id)
    {
        var pago = await _repository.GetByIdAsync(id);

        if (pago == null)
            return null;

        return MapearPago(pago);
    }


    public async Task<PagoResponse?> ReportarAsync(pago pago)
    {
        if (pago == null ||
            pago.usuario_id <= 0 ||
            pago.monto <= 0 ||
            pago.fecha_pago == default ||
            string.IsNullOrWhiteSpace(pago.comprobante_archivo) ||
            pago.comprobante_archivo.Length > 255)
        {
            return null;
        }

        bool tieneCuota = pago.cuota_alquiler_id.HasValue;
        bool tieneGastoComun = pago.gasto_comun_id.HasValue;

        // El pago debe corresponder a una sola obligación.
        if (tieneCuota == tieneGastoComun)
            return null;

        if (tieneCuota)
        {
            var cuota = await _repository.GetCuotaAsync(
                pago.cuota_alquiler_id!.Value);

            if (cuota == null || cuota.estado == "PAGADA")
                return null;

            bool perteneceAlUsuario = await _repository.UsuarioTieneCuotaAsync(
                pago.usuario_id,
                cuota.id);

            if (!perteneceAlUsuario)
                return null;

            decimal totalPagado =
                await _repository.GetTotalPagadoCuotaAsync(cuota.id);

            decimal saldoPendiente = cuota.monto - totalPagado;

            if (pago.monto > saldoPendiente)
                return null;
        }

        if (tieneGastoComun)
        {
            var gasto = await _repository.GetGastoComunAsync(
                pago.gasto_comun_id!.Value);

            if (gasto == null || gasto.estado == "PAGADA")
                return null;

            bool perteneceAlUsuario = await _repository.UsuarioTieneGastoComunAsync(
                pago.usuario_id,
                gasto.id);

            if (!perteneceAlUsuario)
                return null;

            decimal totalPagado =
                await _repository.GetTotalPagadoGastoComunAsync(gasto.id);

            decimal saldoPendiente = gasto.monto - totalPagado;

            if (pago.monto > saldoPendiente)
                return null;
        }

        await _repository.AddAsync(pago);

        var creado = await _repository.GetByIdAsync(pago.id);

        if (creado == null)
            return null;

        return MapearPago(creado);
    }


    public async Task<bool> AprobarAsync(
        int pagoId,
        int administradorId)
    {
        if (pagoId <= 0 || administradorId <= 0)
            return false;

        return await _repository.AprobarAsync(
            pagoId,
            administradorId);
    }

    public async Task<bool> RechazarAsync(
        int pagoId,
        int administradorId,
        string motivo)
    {
        if (pagoId <= 0 ||
            administradorId <= 0 ||
            string.IsNullOrWhiteSpace(motivo) ||
            motivo.Length > 500)
        {
            return false;
        }

        return await _repository.RechazarAsync(
            pagoId,
            administradorId,
            motivo);
    }
}