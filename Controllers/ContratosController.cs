using Microsoft.AspNetCore.Mvc;
using DealerSystem.Data;
using DealerSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;
using System.IO;
using DealerSystem.Services;

namespace DealerSystem.Controllers
{
    public class ContratosController(ApplicationDbContext context, WordService wordService) : Controller
    {
        private readonly ApplicationDbContext _context = context;
        private readonly WordService _wordService = wordService;

        // 🔥 NOMBRES EXACTOS DE ARCHIVOS (IMPORTANTE)
        private const string ACTO_VENTA = "ActoVenta.docx";
        private const string PAGARE = "pagare.docx";
        private const string CARTA = "carta.docx";
        private const string DESCARGO = "descargo.docx";

        // =========================
        // 📄 ACTO DE VENTA
        // =========================
        public async Task<IActionResult> ActoVentaWord(int id)
        {
            return await GenerarDocumento(id, ACTO_VENTA, _wordService.GenerarActoVenta, "ActoVenta");
        }

        // =========================
        // 📄 PAGARÉ
        // =========================
        public async Task<IActionResult> PagareWord(int id)
        {
            return await GenerarDocumento(id, PAGARE, _wordService.GenerarPagare, "Pagare");
        }

        // =========================
        // 📄 CARTA BANCO
        // =========================
        public async Task<IActionResult> CartaBancoWord(int id)
        {
            return await GenerarDocumento(id, CARTA, _wordService.GenerarCartaBanco, "CartaBanco");
        }

        // =========================
        // 📄 DESCARGO
        // =========================
        public async Task<IActionResult> DescargoWord(int id)
        {
            return await GenerarDocumento(id, DESCARGO, _wordService.GenerarDescargo, "Descargo");
        }

        // =========================
        // 🧠 MÉTODO PRO REUTILIZABLE
        // =========================
        private async Task<IActionResult> GenerarDocumento(
            int id,
            string nombrePlantilla,
            Func<string, Ventas, byte[]> metodoGenerador,
            string nombreSalida)
        {
            var venta = await _context.Ventas
                .Include(v => v.Vehiculo)
                .Include(v => v.Comprador)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound("❌ Venta no encontrada");

            var ruta = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "plantillas",
                nombrePlantilla
            );

            // 🔥 VALIDACIÓN PRO (TE DICE EL ERROR REAL)
            if (!System.IO.File.Exists(ruta))
                return Content($"❌ No se encontró la plantilla: {ruta}");

            var archivo = metodoGenerador(ruta, venta);

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"{nombreSalida}_{id}.docx"
            );
        }
    }
}