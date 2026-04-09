using Microsoft.AspNetCore.Mvc;

namespace DealerSystem.Controllers
{
    public class DocumentosController : Controller
    {
        public IActionResult Index()
        {
            string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/documentos");

            var archivos = Directory.GetFiles(carpeta)
                            .Select(Path.GetFileName)
                            .ToList();

            return View(archivos);
        }
    }
}