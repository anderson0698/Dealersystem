using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace DealerSystem.Models
{
    public class Vehiculos
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Marca { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Modelo { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        public int Anio { get; set; }

        [Required, MaxLength(20)]
        public string Color { get; set; } = string.Empty;

        public int Kilometraje { get; set; }

        public decimal Precio { get; set; }

        public decimal PrecioCompra { get; set; }

        // Ruta de imagen en servidor
        public string? Imagen { get; set; }

        // Archivo de imagen temporal (NO BD)
        [NotMapped]
        public IFormFile? ImagenFile { get; set; }

        [Required, MaxLength(20)]
        public string Placa { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Chasis { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Estado { get; set; } = "Disponible";
    }
}