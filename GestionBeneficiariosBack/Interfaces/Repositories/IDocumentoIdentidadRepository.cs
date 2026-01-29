using GestionBeneficiariosBack.Models;

public interface IDocumentoIdentidadRepository
{
    Task<List<DocumentoIdentidad>> GetAllAsync();
    Task<DocumentoIdentidad?> GetByIdAsync(int id);
    Task AddAsync(DocumentoIdentidad documento);
}
