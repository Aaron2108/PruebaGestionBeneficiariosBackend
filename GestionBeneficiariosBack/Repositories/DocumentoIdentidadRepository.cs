using GestionBeneficiariosBack.Context;
using GestionBeneficiariosBack.Models;
using Microsoft.EntityFrameworkCore;

public class DocumentoIdentidadRepository : IDocumentoIdentidadRepository
{
    private readonly AppDbContext _context;

    public DocumentoIdentidadRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DocumentoIdentidad>> GetAllAsync()
    {
        return await _context.DocumentosIdentidad
            .FromSqlRaw("EXEC sp_ListarDocumentosIdentidad")
            .ToListAsync();
    }

    public async Task<DocumentoIdentidad?> GetByIdAsync(int id)
    {
        return await _context.DocumentosIdentidad.FindAsync(id);
    }

    public async Task AddAsync(DocumentoIdentidad documento)
    {
        _context.DocumentosIdentidad.Add(documento);
        await _context.SaveChangesAsync();
    }
}
