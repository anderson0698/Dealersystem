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

        public AuthController(ApplicationDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // 🔓 LOGIN - Página pública
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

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

            // Redirigir según rol
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return user.Rol switch
            {
                "Admin" => RedirectToAction("Index", "Home"),
                "Vendedor" => RedirectToAction("Index", "Ventas"),
                _ => RedirectToAction("Vehiculos", "Public")
            };
        }

        // 🚪 LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // 🔐 REGISTER SOLO ADMIN
        [Authorize(Roles = "Admin")]
        public IActionResult Register() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Usuario user, string password, string confirmarPassword)
        {
            if (password != confirmarPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                return View();
            }

            var existe = await _context.Usuarios.AnyAsync(x => x.Email == user.Email);
            if (existe)
            {
                ViewBag.Error = "Ese email ya está registrado";
                return View();
            }

            user.PasswordHash = _passwordService.Hash(password);

            _context.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Usuarios");
        }

        // 🔁 RECUPERAR CONTRASEÑA
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            ViewBag.Token = token;
            return View();
        }

        // Página acceso denegado
        public IActionResult Denied() => View();
    }
}