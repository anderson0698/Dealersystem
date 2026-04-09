using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DealerSystem.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas.ToListAsync();
            var vehiculos = await _context.Vehiculos.ToListAsync();
            var compradores = await _context.Compradores.ToListAsync();

            List<ReporteDealer> reporte = new List<ReporteDealer>();

            foreach (var venta in ventas)
            {
                var vehiculo = vehiculos.FirstOrDefault(v => v.Id == venta.VehiculosId);
                var comprador = compradores.FirstOrDefault(c => c.Id == venta.CompradorId);

                decimal precioCompra = vehiculo != null ? vehiculo.PrecioCompra : 0;
                decimal precioVenta = venta.Precio;

                decimal ganancia = precioVenta - precioCompra;

                reporte.Add(new ReporteDealer
                {
                    Vehiculo = vehiculo != null ? vehiculo.Marca + " " + vehiculo.Modelo : "N/A",
                    Comprador = comprador != null ? comprador.Nombre : "N/A",
                    PrecioCompra = precioCompra,
                    PrecioVenta = precioVenta,
                    Ganancia = ganancia,
                    FechaVenta = venta.Fecha
                });
            }

            ViewBag.TotalVentas = reporte.Count;
            ViewBag.TotalGanancia = reporte.Sum(r => r.Ganancia);
            ViewBag.TotalVendido = reporte.Sum(r => r.PrecioVenta);

            return View(reporte);
        }
    }
}