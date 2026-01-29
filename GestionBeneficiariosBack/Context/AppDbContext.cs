using GestionBeneficiariosBack.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBeneficiariosBack.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }
        public DbSet<DocumentoIdentidad> DocumentosIdentidad { get; set; }
        public DbSet<Beneficiario> Beneficiarios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentoIdentidad>()
                .ToTable("DocumentoIdentidad");

            modelBuilder.Entity<Beneficiario>()
                .ToTable("Beneficiario");
        }
    }
}
