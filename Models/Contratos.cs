using System;

namespace DealerSystem.Models
{
    public class Contratos
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int Vehiculos { get; set; }

        public int Comprador { get; set; }

        public decimal Precio { get; set; }

        public string TipoContrato { get; set; } = "";

        public int Cuotas { get; set; }

        public decimal Inicial { get; set; }

        public decimal CuotaMensual { get; set; }

        public string Observacion { get; set; } = "";

        // PDF guardado
        public byte[]? ArchivoPDF { get; set; }
    }
}