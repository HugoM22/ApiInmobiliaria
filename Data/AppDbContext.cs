using Microsoft.EntityFrameworkCore;
using Inmobiliaria.Api.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> o) : base(o) { }

    public DbSet<Propietario> Propietarios => Set<Propietario>();
    public DbSet<Inmueble> Inmuebles => Set<Inmueble>();
    public DbSet<Inquilino> Inquilinos => Set<Inquilino>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // email único para propietarios
        mb.Entity<Propietario>().HasIndex(p => p.Email).IsUnique();

        // nro de pago único por contrato
        mb.Entity<Pago>().HasIndex(p => new { p.IdContrato, p.Nro }).IsUnique();
    }
}