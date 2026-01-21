using Denuncias.Api.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
     
    public DbSet<Denuncia> Denuncias { get; set; }
    public DbSet<UsuarioInterno> UsuariosInternos { get; set; }
    public DbSet<EstadoDenuncia> EstadosDenuncia { get; set; }
    public DbSet<HistorialEstado> HistorialEstados { get; set; }
    public DbSet<Ciudadano> Ciudadanos { get; set; }
    public DbSet<TipoDenuncia> TiposDenuncia { get; set; }

}
