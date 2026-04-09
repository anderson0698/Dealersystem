using System;
using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class PagaresNotaria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DeudorNombre { get; set; }

        [Required]
        public string DeudorCedula { get; set; }

        [Required]
        public decimal Monto { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaPago { get; set; }

        public string AcreedorNombre { get; set; }

        public string Condiciones { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaContrato { get; set; }
    }
}