using DealerSystem.Data;
using DealerSystem.Models;
using DealerSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace DealerSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly EmailService _emailService;

        public AuthController(
            ApplicationDbContext context,
            PasswordService passwordService,
            EmailService emailService)
        {
            _context = context;
            _passwordService = passwordService;
            _emailService = emailService;
        }

        // =========================
        // LOGIN
        // =========================
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe, string returnUrl)
        {
            var user = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null || user.Bloqueado)
            {
                ViewBag.Error = "Usuario inválido o bloqueado";
                return View();
            }

            if (!_passwordService.Verificar(password, user.PasswordHash))
            {
                user.IntentosFallidos++;

                if (user.IntentosFallidos >= 3)
                    user.Bloqueado = true;

                await _context.SaveChangesAsync();

                ViewBag.Error = "Contraseña incorrecta";
                return View();
            }

            user.IntentosFallidos = 0;
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Nombre),
                new Claim(ClaimTypes.Role, user.Rol)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = rememberMe }
            );

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return user.Rol switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Vendedor" => RedirectToAction("Index", "Ventas"),
                _ => RedirectToAction("Vehiculos", "Public")
            };
        }

        // =========================
        // LOGOUT
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // =========================
        // FORGOT PASSWORD
        // =========================
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Debes ingresar un email";
                return View();
            }

            var user = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "El correo no existe";
                return View();
            }

            var token = Guid.NewGuid().ToString();

            user.TokenRecuperacion = token;
            user.TokenExpira = DateTime.UtcNow.AddMinutes(15);

            await _context.SaveChangesAsync();

            var link = Url.Action("ResetPassword", "Auth", new { token }, Request.Scheme);

            try
            {
                _emailService.Enviar(
                    user.Email,
                    "Recuperación de contraseña",
                    $@"<h3>Recuperación de cuenta</h3>
                       <p>Haz clic en el siguiente botón:</p>
                       <a href='{link}'>Reset Password</a>
                       <p>Este enlace expira en 15 minutos</p>"
                );
            }
            catch
            {
                ViewBag.Error = "No se pudo enviar el correo";
                return View();
            }

            ViewBag.Message = "Revisa tu correo para continuar";
            return View();
        }

        // =========================
        // RESET PASSWORD
        // =========================
        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login");

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string token, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                ViewBag.Token = token;
                return View();
            }

            var user = await _context.Usuarios
                .FirstOrDefaultAsync(x => x.TokenRecuperacion == token);

            if (user == null || user.TokenExpira < DateTime.UtcNow)
            {
                ViewBag.Error = "Token inválido o expirado";
                return View();
            }

            user.PasswordHash = _passwordService.Hash(password);
            user.TokenRecuperacion = null;
            user.TokenExpira = null;

            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // =========================
        // DENIED
        // =========================
        public IActionResult Denied() => View();
    }
}