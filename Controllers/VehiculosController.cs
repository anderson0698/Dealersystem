using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace DealerSystem.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VehiculosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================
        // METODO PRO PARA GUARDAR IMAGEN
        // ============================
        private async Task<string> GuardarImagen(IFormFile imagenFile)
        {
            if (imagenFile == null || imagenFile.Length == 0)
                return "/imagenes/no-image.png";

            string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagenes");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            string nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(imagenFile.FileName);

            string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await imagenFile.CopyToAsync(stream);
            }

            return "/imagenes/" + nombreArchivo;
        }

        // ============================
        // LISTA DE VEHICULOS
        // ============================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Vehiculos.ToListAsync());
        }

        // ============================
        // DETALLES
        // ============================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        // ============================
        // CREATE (FORMULARIO)
        // ============================
        public IActionResult Create()
        {
            return View();
        }

        // ============================
        // CREATE POST (CORREGIDO)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehiculos vehiculo, IFormFile imagenFile)
        {
            vehiculo.Imagen = await GuardarImagen(imagenFile);

            if (ModelState.IsValid)
            {
                _context.Vehiculos.Add(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }

        // ============================
        // EDIT
        // ============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        // ============================
        // EDIT POST (PRO)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehiculos vehiculo, IFormFile imagenFile)
        {
            if (id != vehiculo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var vehiculoBD = await _context.Vehiculos
                        .AsNoTracking()
                        .FirstOrDefaultAsync(v => v.Id == id);

                    if (vehiculoBD == null)
                        return NotFound();

                    if (imagenFile != null)
                        vehiculo.Imagen = await GuardarImagen(imagenFile);
                    else
                        vehiculo.Imagen = vehiculoBD.Imagen;

                    _context.Update(vehiculo);
                    await _context.SaveChangesAsync();
                }
                catch (Exception)
                {
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(vehiculo);
        }

        // ============================
        // DELETE
        // ============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (vehiculo == null)
                return NotFound();

            return View(vehiculo);
        }

        // ============================
        // DELETE CONFIRMADO
        // ============================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);

            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}