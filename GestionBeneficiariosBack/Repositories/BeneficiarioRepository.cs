using GestionBeneficiariosBack.Context;
using GestionBeneficiariosBack.Models;
using Microsoft.EntityFrameworkCore;

public class BeneficiarioRepository : IBeneficiarioRepository
{
    private readonly AppDbContext _context;

    public BeneficiarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Beneficiario>> GetAllAsync()
    {
        return await _context.Beneficiarios.ToListAsync();
    }

    public async Task<Beneficiario?> GetByIdAsync(int id)
    {
        return await _context.Beneficiarios.FindAsync(id);
    }

    public async Task AddAsync(Beneficiario beneficiario)
    {
        _context.Beneficiarios.Add(beneficiario);
        await _context.SaveChangesAsync();
    }
}
