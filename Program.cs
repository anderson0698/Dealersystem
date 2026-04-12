using DealerSystem.Data;
using DealerSystem.Models;
using DealerSystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// =========================
// MVC
// =========================
builder.Services.AddControllersWithViews();

// =========================
// DB
// =========================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================
// AUTH
// =========================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Denied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

// =========================
// AUTHORIZATION
// =========================
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

// =========================
// SERVICES
// =========================
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<WordService>();
builder.Services.AddScoped<EmailService>();

var app = builder.Build();

// =========================
// MIDDLEWARE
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
// ROUTES
// =========================
app.MapControllerRoute(
    name: "public",
    pattern: "{controller=Public}/{action=Vehiculos}/{id?}");

app.MapControllerRoute(
    name: "auth",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// =========================
// 🔥 AUTO CREAR ADMIN (CLAVE PARA QUE TE FUNCIONE)
// =========================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();

    if (!context.Usuarios.Any(x => x.Email == "tony@gmail.com"))
    {
        context.Usuarios.Add(new Usuario
        {
            Nombre = "Admin",
            Email = "tony@gmail.com",
            PasswordHash = passwordService.Hash("123456"),
            Rol = "Admin",
            IntentosFallidos = 0,
            Bloqueado = false
        });

        context.SaveChanges();
    }
}

app.Run();