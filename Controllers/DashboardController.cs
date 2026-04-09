using Microsoft.AspNetCore.Mvc;
using DealerSystem.Data;
using System.Linq;

namespace DealerSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.VehiculosDisponibles = _context.Vehiculos
                .Count(v => v.Estado == "Disponible");

            ViewBag.VehiculosVendidos = _context.Vehiculos
                .Count(v => v.Estado == "Vendido");

            ViewBag.TotalVentas = _context.Ventas.Count();

            ViewBag.TotalDinero = _context.Ventas.Sum(v => v.Total);

            // Datos para la gráfica
            var ventasPorMes = _context.Ventas
                .GroupBy(v => v.Fecha.Month)
                .Select(g => new
                {
                    Mes = g.Key,
                    Total = g.Sum(v => v.Total)
                })
                .ToList();

            ViewBag.Meses = ventasPorMes.Select(v => v.Mes).ToList();
            ViewBag.Montos = ventasPorMes.Select(v => v.Total).ToList();

            return View();
        }
    }
}