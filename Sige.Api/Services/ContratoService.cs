
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class ContratoService : IContratoService
{
    private readonly IContratoRepository _repository;

    public ContratoService(IContratoRepository repository)
    {
        _repository = repository;
    }

    private ContratoResponse MapearContrato(contrato contrato)
    {
        return new ContratoResponse
        {
            id = contrato.id,
            unidad_id = contrato.unidad_id,
            numero_unidad = contrato.unidad.numero,
            piso = contrato.unidad.piso,
            fecha_inicio = contrato.fecha_inicio,
            fecha_fin = contrato.fecha_fin,
            alquiler_mensual = contrato.alquiler_mensual,
            tipo_garantia = contrato.tipo_garantia,
            estado = contrato.estado,
            fecha_creacion = contrato.fecha_creacion,

            inquilinos = contrato.contrato_usuarios
                .Select(cu => new ContratoInquilinoResponse
                {
                    usuario_id = cu.usuario_id,
                    nombre = cu.usuario.nombre,
                    apellido = cu.usuario.apellido,
                    email = cu.usuario.email,
                    activo = cu.activo,
                    fecha_baja = cu.fecha_baja
                })
                .ToList()
        };
    }

    public async Task<List<ContratoResponse>> GetAllAsync()
    {
        await _repository.ActualizarContratosVencidosAsync();

        var contratos = await _repository.GetAllAsync();

        return contratos.Select(MapearContrato).ToList();
    }

    public async Task<ContratoResponse?> GetByIdAsync(int id)
    {
        var contrato = await _repository.GetByIdAsync(id);

        if (contrato == null)
            return null;

        return MapearContrato(contrato);
    }

    public async Task<List<usuario>> GetInquilinosActivosAsync()
    {
        return await _repository.GetInquilinosActivosAsync();
    }

    public async Task<ContratoResponse?> CreateAsync(
        contrato contrato,
        List<int> inquilinoIds)
    {
        if (contrato.unidad_id <= 0 ||
            contrato.alquiler_mensual <= 0 ||
            contrato.fecha_fin <= contrato.fecha_inicio ||
            string.IsNullOrWhiteSpace(contrato.tipo_garantia) ||
            inquilinoIds == null ||
            !inquilinoIds.Any())
        {
            return null;
        }

        bool unidadActiva =
            await _repository.UnidadEstaActivaAsync(contrato.unidad_id);

        if (!unidadActiva)
            return null;

        bool unidadOcupada =
            await _repository.UnidadTieneContratoActivoAsync(contrato.unidad_id);

        if (unidadOcupada)
            return null;

        var seleccionados = inquilinoIds.Distinct().ToList();

        var inquilinosActivos =
            await _repository.GetInquilinosActivosAsync();

        if (seleccionados.Any(id =>
            !inquilinosActivos.Any(u => u.id == id)))
        {
            return null;
        }

        await _repository.AddAsync(contrato, seleccionados);

        var creado = await _repository.GetByIdAsync(contrato.id);

        if (creado == null)
            return null;

        return MapearContrato(creado);
    }

    public async Task<bool> ActualizarInquilinosAsync(
        int contratoId,
        List<int> inquilinoIds)
    {
        if (inquilinoIds == null)
            return false;

        var contrato = await _repository.GetByIdAsync(contratoId);

        if (contrato == null)
            return false;

        var seleccionados = inquilinoIds.Distinct().ToList();

        var inquilinosActivos =
            await _repository.GetInquilinosActivosAsync();

        if (seleccionados.Any(id =>
            !inquilinosActivos.Any(u => u.id == id)))
        {
            return false;
        }

        return await _repository.ActualizarInquilinosAsync(
            contratoId,
            seleccionados);
    }

    public async Task<bool> ActivarAsync(int contratoId)
    {
        return await _repository.ActivarAsync(contratoId);
    }

    public async Task ActualizarContratosVencidosAsync()
    {
        await _repository.ActualizarContratosVencidosAsync();
    }
}