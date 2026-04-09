using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class Compradores
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Cedula { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        // Sexo: F o M
        [MaxLength(1)]
        public string? Sexo { get; set; }
    }
}