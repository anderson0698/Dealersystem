using DealerSystem.Data;
using DealerSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// =========================
// Servicios MVC
// =========================
builder.Services.AddControllersWithViews();

// =========================
// Configuración de DB
// =========================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================
// Configuración de autenticación
// =========================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";           // Página de login
        options.AccessDeniedPath = "/Auth/Denied";   // Acceso denegado
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;            // Extiende sesión automáticamente
    });

// =========================
// Protección global de rutas
// =========================
builder.Services.AddAuthorization(options =>
{
    // Por defecto, todas las rutas requieren autenticación
    options.FallbackPolicy = options.DefaultPolicy;
});

// =========================
// Servicios propios
// =========================
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<WordService>();

var app = builder.Build();

// =========================
// Middleware
// =========================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// =========================
// Rutas
// =========================

// Página pública de vehículos (inicio del sitio)
app.MapControllerRoute(
    name: "public",
    pattern: "{controller=Public}/{action=Vehiculos}/{id?}");

// Login y autenticación
app.MapControllerRoute(
    name: "auth",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

// Panel administrativo protegido
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// =========================
// Ejecutar app
// =========================
app.Run();