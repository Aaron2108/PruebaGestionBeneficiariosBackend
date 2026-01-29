using GestionBeneficiariosBack.Models;

public class DocumentoIdentidadService : IDocumentoIdentidadService
{
    private readonly IDocumentoIdentidadRepository _repository;

    public DocumentoIdentidadService(IDocumentoIdentidadRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<DocumentoIdentidad>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<DocumentoIdentidad?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<DocumentoIdentidad> CreateAsync(DocumentoIdentidad documento)
    {
        await _repository.AddAsync(documento);
        return documento;
    }
}
