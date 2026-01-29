using GestionBeneficiariosBack.Context;
using GestionBeneficiariosBack.DTOs.Beneficiarios;
using GestionBeneficiariosBack.Models;
using Microsoft.EntityFrameworkCore;

public class BeneficiarioService : IBeneficiarioService
{
    private readonly AppDbContext _context;

    public BeneficiarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BeneficiarioDto>> GetAllAsync()
    {
        return await _context.Beneficiarios
            .Include(b => b.DocumentoIdentidad)
            .Select(b => new BeneficiarioDto
            {
                Id = b.Id,
                Nombres = b.Nombres,
                Apellidos = b.Apellidos,
                DocumentoIdentidadId = b.DocumentoIdentidadId,
                DocumentoIdentidadNombre = b.DocumentoIdentidad.Nombre,
                NumeroDocumento = b.NumeroDocumento,
                FechaNacimiento = b.FechaNacimiento,
                Sexo = b.Sexo
            })
            .ToListAsync();
    }

    public async Task<BeneficiarioDto?> GetByIdAsync(int id)
    {
        return await _context.Beneficiarios
            .Include(b => b.DocumentoIdentidad)
            .Where(b => b.Id == id)
            .Select(b => new BeneficiarioDto
            {
                Id = b.Id,
                Nombres = b.Nombres,
                Apellidos = b.Apellidos,
                DocumentoIdentidadId = b.DocumentoIdentidadId,
                DocumentoIdentidadNombre = b.DocumentoIdentidad.Nombre,
                NumeroDocumento = b.NumeroDocumento,
                FechaNacimiento = b.FechaNacimiento,
                Sexo = b.Sexo
            })
            .FirstOrDefaultAsync();
    }

    public async Task<BeneficiarioDto> CreateAsync(CreateBeneficiarioDto dto)
    {
        var beneficiario = new Beneficiario
        {
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            DocumentoIdentidadId = dto.DocumentoIdentidadId,
            NumeroDocumento = dto.NumeroDocumento,
            FechaNacimiento = dto.FechaNacimiento,
            Sexo = dto.Sexo
        };

        _context.Beneficiarios.Add(beneficiario);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(beneficiario.Id)!;
    }

    public async Task<bool> UpdateAsync(int id, UpdateBeneficiarioDto dto)
    {
        var beneficiario = await _context.Beneficiarios.FindAsync(id);
        if (beneficiario == null) return false;

        beneficiario.Nombres = dto.Nombres;
        beneficiario.Apellidos = dto.Apellidos;
        beneficiario.DocumentoIdentidadId = dto.DocumentoIdentidadId;
        beneficiario.NumeroDocumento = dto.NumeroDocumento;
        beneficiario.FechaNacimiento = dto.FechaNacimiento;
        beneficiario.Sexo = dto.Sexo;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var beneficiario = await _context.Beneficiarios.FindAsync(id);
        if (beneficiario == null) return false;

        _context.Beneficiarios.Remove(beneficiario);
        await _context.SaveChangesAsync();
        return true;
    }
}
