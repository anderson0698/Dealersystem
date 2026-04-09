using Microsoft.AspNetCore.Mvc;
using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DealerSystem.Controllers
{
    public class FormulariosDescargoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FormulariosDescargoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // LISTA
        // =========================
        public async Task<IActionResult> Index()
        {
            var lista = await _context.FormulariosDescargo.ToListAsync();
            return View(lista);
        }

        // =========================
        // CREATE GET
        // =========================
        [HttpGet]
        public IActionResult Create()
        {
            return View(new FormularioDescargoModel());
        }

        // =========================
        // CREATE POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FormularioDescargoModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                _context.FormulariosDescargo.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ModelState.AddModelError("", "Error al guardar");
                return View(model);
            }
        }
    }
}