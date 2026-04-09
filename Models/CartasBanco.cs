using System;
using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class CartasBanco
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ClienteNombre { get; set; }

        [Required]
        public string Banco { get; set; }

        [Required]
        public string Motivo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaContrato { get; set; }
    }
}