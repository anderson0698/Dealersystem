using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace DealerSystem.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================
        // LISTA
        // ======================
        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Vehiculo)
                .Include(v => v.Comprador)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            return View(ventas);
        }

        // ======================
        // CREATE
        // ======================
        public IActionResult Create()
        {
            ViewBag.Vehiculos = _context.Vehiculos
                .Where(v => v.Estado == "Disponible")
                .ToList();

            ViewBag.Compradores = _context.Compradores.ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ventas venta)
        {
            if (ModelState.IsValid)
            {
                var vehiculo = await _context.Vehiculos.FindAsync(venta.VehiculosId);

                if (vehiculo == null)
                    return NotFound();

                

                // 🔥 GANANCIA
                decimal ganancia = venta.Precio - vehiculo.PrecioCompra;

                _context.Add(venta);

                // CAMBIAR ESTADO
                vehiculo.Estado = "Vendido";

                await _context.SaveChangesAsync();

                TempData["Ganancia"] = $"Ganancia: RD$ {ganancia:N2}";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            ViewBag.Compradores = _context.Compradores.ToList();

            return View(venta);
        }
    }
}