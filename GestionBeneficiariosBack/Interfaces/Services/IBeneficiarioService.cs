using GestionBeneficiariosBack.DTOs.Beneficiarios;

public interface IBeneficiarioService
{
    Task<List<BeneficiarioDto>> GetAllAsync();
    Task<BeneficiarioDto?> GetByIdAsync(int id);
    Task<BeneficiarioDto> CreateAsync(CreateBeneficiarioDto dto);
    Task<bool> UpdateAsync(int id, UpdateBeneficiarioDto dto);
    Task<bool> DeleteAsync(int id);
}
