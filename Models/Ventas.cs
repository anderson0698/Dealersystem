using System;

namespace DealerSystem.Models
{
    public class Ventas
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        // FOREIGN KEYS
        public int VehiculosId { get; set; }
        public int CompradorId { get; set; }

        // RELACIONES
        public Vehiculos? Vehiculo { get; set; }
        public Compradores? Comprador { get; set; }

        public decimal Precio { get; set; }

        // ❌ ELIMINADO ITBIS

        public decimal Total { get; set; }
    }
}