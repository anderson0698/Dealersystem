using Microsoft.AspNetCore.Mvc;
using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace DealerSystem.Controllers
{
    [AllowAnonymous] // Permite acceso sin login
    public class PublicController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6; // 6 autos por página

        public PublicController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Página pública de vehículos con filtros, búsqueda y paginación
        public async Task<IActionResult> Vehiculos(string estadoFiltro, string orden, string search, int page = 1)
        {
            var vehiculos = _context.Vehiculos.AsQueryable();

            // FILTRO POR ESTADO
            if (!string.IsNullOrEmpty(estadoFiltro) && estadoFiltro != "Todos")
                vehiculos = vehiculos.Where(v => v.Estado == estadoFiltro);

            // BUSCADOR POR MARCA O MODELO
            if (!string.IsNullOrEmpty(search))
                vehiculos = vehiculos.Where(v => v.Marca.Contains(search) || v.Modelo.Contains(search));

            // ORDENAMIENTO
            vehiculos = orden switch
            {
                "PrecioAsc" => vehiculos.OrderBy(v => v.Precio),
                "PrecioDesc" => vehiculos.OrderByDescending(v => v.Precio),
                "AnioAsc" => vehiculos.OrderBy(v => v.Anio),
                "AnioDesc" => vehiculos.OrderByDescending(v => v.Anio),
                _ => vehiculos.OrderByDescending(v => v.Id)
            };

            // PAGINACIÓN
            var totalItems = await vehiculos.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var vehiculosPaginados = await vehiculos
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.EstadoFiltro = estadoFiltro;
            ViewBag.Orden = orden;
            ViewBag.Search = search;

            return View(vehiculosPaginados);
        }
    }
}