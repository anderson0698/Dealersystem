using Microsoft.EntityFrameworkCore;
using DealerSystem.Models;

namespace DealerSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ===============================
        // DBSETS
        // ===============================
        public DbSet<ActosVenta> ActosVenta { get; set; }
        public DbSet<FormularioDescargoModel> FormulariosDescargo { get; set; }
        public DbSet<PagaresNotaria> PagaresNotaria { get; set; }
        public DbSet<CartasBanco> CartasBanco { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Vehiculos> Vehiculos { get; set; }
        public DbSet<Compradores> Compradores { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<LogActividad> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===============================
            // TABLAS
            // ===============================
            modelBuilder.Entity<ActosVenta>().ToTable("ActosVenta");
            modelBuilder.Entity<FormularioDescargoModel>().ToTable("FormulariosDescargo");
            modelBuilder.Entity<PagaresNotaria>().ToTable("PagaresNotaria");
            modelBuilder.Entity<CartasBanco>().ToTable("CartasBanco");

            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Vehiculos>().ToTable("Vehiculos");
            modelBuilder.Entity<Compradores>().ToTable("Compradores");
            modelBuilder.Entity<Ventas>().ToTable("Ventas");
            modelBuilder.Entity<LogActividad>().ToTable("Logs");

            // ===============================
            // DECIMALES GLOBAL
            // ===============================
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var props = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

                foreach (var prop in props)
                {
                    prop.SetColumnType("decimal(18,2)");
                }
            }

            // ===============================
            // INDICES
            // ===============================
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Compradores>()
                .HasIndex(c => c.Cedula)
                .IsUnique();

            // ===============================
            // CONFIG EXTRA
            // ===============================
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<CartasBanco>()
                .Property(c => c.ClienteNombre)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<LogActividad>()
                .Property(l => l.Fecha)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}