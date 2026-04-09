using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace DealerSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTAR USUARIOS
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // CREAR USUARIO
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            if (!ModelState.IsValid)
                return View(usuario);

            // Aquí puedes encriptar PasswordHash
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Usuario creado correctamente!";
            return RedirectToAction(nameof(Index));
        }

        // BLOQUEAR / DESBLOQUEAR USUARIO
        public async Task<IActionResult> Toggle(int id)
        {
            var user = await _context.Usuarios.FindAsync(id);
            if (user != null)
            {
                user.Bloqueado = !user.Bloqueado;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}