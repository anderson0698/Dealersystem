using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace DealerSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Estadísticas
            ViewBag.VehiculosDisponibles = await _context.Vehiculos
                .Where(v => v.Estado == "Disponible")
                .CountAsync();

            ViewBag.VehiculosVendidos = await _context.Vehiculos
                .Where(v => v.Estado == "Vendido")
                .CountAsync();

            ViewBag.TotalVentas = await _context.Ventas.CountAsync();

            ViewBag.TotalDinero = await _context.Ventas
                .SumAsync(v => (decimal?)v.Total) ?? 0;

            // 🔥 ÚLTIMAS VENTAS CON RELACIONES
            ViewBag.UltimasVentas = await _context.Ventas
                .Include(v => v.Vehiculo)
                .Include(v => v.Comprador)
                .OrderByDescending(v => v.Fecha)
                .Take(5)
                .ToListAsync();

            // Ventas por mes
            var ventasMes = await _context.Ventas
                .GroupBy(v => v.Fecha.Month)
                .Select(g => new
                {
                    Mes = g.Key,
                    Total = g.Sum(v => v.Total)
                })
                .ToListAsync();

            ViewBag.VentasMes = ventasMes;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}