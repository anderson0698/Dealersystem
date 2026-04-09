using System;
using System.ComponentModel.DataAnnotations;

namespace DealerSystem.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Contraseña")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Vendedor";

        // Seguridad: Control de intentos y bloqueo
        public int IntentosFallidos { get; set; } = 0;
        public bool Bloqueado { get; set; } = false;

        // Recuperación de contraseña
        public string? TokenRecuperacion { get; set; }
        public DateTime? TokenExpira { get; set; }

        // Permitir al administrador eliminar
        public bool PuedeEliminar() => Rol != "Admin";
    }
}