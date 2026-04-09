using System;
using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class ActosVenta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre del comprador")]
        public string CompradorNombre { get; set; }

        [Required]
        [Display(Name = "Cédula del comprador")]
        public string CompradorCedula { get; set; }

        [Required]
        [Display(Name = "Tipo de vehículo")]
        public string VehiculoTipo { get; set; }

        [Required]
        [Display(Name = "Marca")]
        public string VehiculoMarca { get; set; }

        [Required]
        [Display(Name = "Modelo")]
        public string VehiculoModelo { get; set; }

        [Required]
        [Display(Name = "Año")]
        public int VehiculoAno { get; set; }

        [Required]
        [Display(Name = "Color")]
        public string VehiculoColor { get; set; }

        [Required]
        [Display(Name = "Placa")]
        public string VehiculoPlaca { get; set; }

        [Required]
        [Display(Name = "Chasis")]
        public string VehiculoChasis { get; set; }

        [Required]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Required]
        [Display(Name = "Fecha del contrato")]
        [DataType(DataType.Date)]
        public DateTime FechaContrato { get; set; }

        [Display(Name = "Nombre del Notario")]
        public string NotarioNombre { get; set; } = "DR. MÁXIMO BAEZ PERALTA";

        [Display(Name = "Matrícula Notario")]
        public string NotarioMatricula { get; set; } = "4532";
    }
}