using System;

namespace DealerSystem.Models
{
    public class LogActividad
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}