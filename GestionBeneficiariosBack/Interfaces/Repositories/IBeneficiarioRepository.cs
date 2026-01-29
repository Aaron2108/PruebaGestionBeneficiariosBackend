using GestionBeneficiariosBack.Models;

public interface IBeneficiarioRepository
{
    Task<List<Beneficiario>> GetAllAsync();
    Task<Beneficiario?> GetByIdAsync(int id);
    Task AddAsync(Beneficiario beneficiario);
}
