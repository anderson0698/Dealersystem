using System;
using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class FormularioDescargoModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CompradorNombre { get; set; } = string.Empty;

        [Required]
        public string CompradorCedula { get; set; } = string.Empty;

        [Required]
        public string VehiculoMarca { get; set; } = string.Empty;

        [Required]
        public string VehiculoModelo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaContrato { get; set; } = DateTime.Today;

        public string? Observaciones { get; set; }
    }
}