using GestionBeneficiariosBack.Models;

public interface IDocumentoIdentidadService
{
    Task<List<DocumentoIdentidad>> GetAllAsync();
    Task<DocumentoIdentidad?> GetByIdAsync(int id);
    Task<DocumentoIdentidad> CreateAsync(DocumentoIdentidad documento);
}
