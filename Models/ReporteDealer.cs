namespace DealerSystem.Models
{
    public class ReporteDealer
    {
        public string Vehiculo { get; set; }

        public string Comprador { get; set; }

        public decimal PrecioCompra { get; set; }

        public decimal PrecioVenta { get; set; }

        public decimal Ganancia { get; set; }

        public DateTime FechaVenta { get; set; }
    }
}