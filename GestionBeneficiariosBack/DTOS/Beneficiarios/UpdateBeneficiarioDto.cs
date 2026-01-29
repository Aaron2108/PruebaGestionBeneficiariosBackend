using System.ComponentModel.DataAnnotations;

namespace GestionBeneficiariosBack.DTOs.Beneficiarios
{
    public class UpdateBeneficiarioDto
    {
        [Required]
        public string Nombres { get; set; } = null!;

        [Required]
        public string Apellidos { get; set; } = null!;

        [Required]
        public int DocumentoIdentidadId { get; set; }

        [Required]
        public string NumeroDocumento { get; set; } = null!;

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        public string Sexo { get; set; } = null!;
    }
}
