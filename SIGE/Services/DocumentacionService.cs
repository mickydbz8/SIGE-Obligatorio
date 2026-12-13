using Microsoft.EntityFrameworkCore;
using SIGE.Data;

namespace SIGE.Services;

public class DocumentacionService
{
    private readonly SigeDbContext _db;

    public DocumentacionService(SigeDbContext db)
    {
        _db = db;
    }

    // OBTENER DOCUMENTOS DE MYSQL
    public async Task<List<DocumentoListadoDto>> ObtenerTodosAsync()
    {
        return await _db.Database
            .SqlQueryRaw<DocumentoListadoDto>("""
                SELECT
                    id AS Id,
                    contrato_id AS ContratoId,
                    COALESCE(tipo, 'OTRO') AS Tipo,
                    nombre_archivo AS NombreArchivo,
                    COALESCE(descripcion, '') AS Descripcion,
                    fecha_carga AS FechaCarga
                FROM documentos
                ORDER BY fecha_carga DESC, id DESC
                """)
            .ToListAsync();
    }
}

// DTO PARA MOSTRAR DOCUMENTOS
public class DocumentoListadoDto
{
    public int Id { get; set; }

    public int? ContratoId { get; set; }

    public string Tipo { get; set; } = "";

    public string NombreArchivo { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public DateTime? FechaCarga { get; set; }
}
