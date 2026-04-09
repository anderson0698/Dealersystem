using DealerSystem.Data;
using DealerSystem.Models;

namespace DealerSystem.Services
{
    public class LogService
    {
        private readonly ApplicationDbContext _context;

        public LogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Guardar(string usuario, string accion)
        {
            var log = new LogActividad
            {
                Usuario = usuario,
                Accion = accion
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}