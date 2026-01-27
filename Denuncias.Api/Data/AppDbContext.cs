using Microsoft.EntityFrameworkCore;
using Denuncias.Api.Entities;
using Denuncias.Api.Helpers;

namespace Denuncias.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Denuncia> Denuncias => Set<Denuncia>();
        public DbSet<Ciudadano> Ciudadanos => Set<Ciudadano>();
        public DbSet<TipoDenuncia> TiposDenuncia => Set<TipoDenuncia>();
        public DbSet<EstadoDenuncia> EstadosDenuncia => Set<EstadoDenuncia>();
        public DbSet<HistorialEstado> HistorialesEstados => Set<HistorialEstado>();
        public DbSet<UsuarioInterno> UsuariosInternos => Set<UsuarioInterno>();
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<ObservacionDenuncia> ObservacionesDenuncia { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Denuncia
            modelBuilder.Entity<Denuncia>()
                .HasOne(d => d.Ciudadano)
                .WithMany(c => c.Denuncias)
                .HasForeignKey(d => d.CiudadanoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Denuncia>()
                .HasOne(d => d.TipoDenuncia)
                .WithMany(t => t.Denuncias)
                .HasForeignKey(d => d.TipoDenunciaId);

            modelBuilder.Entity<Denuncia>()
                .HasOne(d => d.EstadoActual)
                .WithMany()
                .HasForeignKey(d => d.EstadoActualId)
                .OnDelete(DeleteBehavior.Restrict);

            //Usuario interno - Rol
            modelBuilder.Entity<UsuarioInterno>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.UsuariosInternos)
                .HasForeignKey(u => u.RolId);

            //HistorialEstado
            modelBuilder.Entity<HistorialEstado>()
                .HasOne(h => h.Denuncia)
                .WithMany(d => d.HistorialEstados)
                .HasForeignKey(h => h.DenunciaId);

            modelBuilder.Entity<HistorialEstado>()
                .HasOne(h => h.UsuarioInterno)
                .WithMany(u => u.HistorialEstados)
                .HasForeignKey(h => h.UsuarioInternoId);

            modelBuilder.Entity<HistorialEstado>()
                .HasOne(h => h.EstadoAnterior)
                .WithMany()
                .HasForeignKey(h => h.EstadoAnteriorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistorialEstado>()
                .HasOne(h => h.EstadoNuevo)
                .WithMany()
                .HasForeignKey(h => h.EstadoNuevoId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<EstadoDenuncia>().HasData(
                new EstadoDenuncia { Id = 1, Nombre = "Pendiente" },
                new EstadoDenuncia { Id = 2, Nombre = "EnInvestigacion" },
                new EstadoDenuncia { Id = 3, Nombre = "Archivado" },
                new EstadoDenuncia { Id = 4, Nombre = "Resuelto" }
            );

            modelBuilder.Entity<TipoDenuncia>().HasData(
                new TipoDenuncia { Id = 1, Nombre = "Robo/Hurto" },
                new TipoDenuncia { Id = 2, Nombre = "Violencia" },
                new TipoDenuncia { Id = 3, Nombre = "Corrupción" }
            );

            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Operador judicial" },
                new Rol { Id = 2, Nombre = "Supervisor" }
            );

            modelBuilder.Entity<UsuarioInterno>().HasData(
                new UsuarioInterno
                {
                    Id = 1,
                    Nombre = "María",
                    Apellido = "Gómez",
                    Email = "mariagomez@gmail.com",
                    PasswordHash = PasswordHasher.Hash("123"),
                    RolId = 1
                },
                new UsuarioInterno
                {
                    Id = 2,
                    Nombre = "María",
                    Apellido = "Gómez",
                    Email = "mariag@gmail.com",
                    PasswordHash = PasswordHasher.Hash("123"),
                    RolId = 1
                },
                new UsuarioInterno
                {
                    Id = 3,
                    Nombre = "María",
                    Apellido = "Gómez",
                    Email = "usuario@supervisor.com",
                    PasswordHash = PasswordHasher.Hash("123"),
                    RolId = 2
                }
            );

            modelBuilder.Entity<Ciudadano>().HasData(
                new Ciudadano
                {
                    Id = 1,
                    Dni = 12345678,
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Direccion = "Calle Falsa 123",
                    Localidad = "San Francisco",
                    Provincia = "Córdoba",
                    Telefono = "3564123456",
                    Email = "juan.perez@mail.com"
                }
            );
        }
    }
}
