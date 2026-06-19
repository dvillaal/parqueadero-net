using Microsoft.EntityFrameworkCore;
using Parqueadero.Domain.Entities;

namespace Parqueadero.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Vehiculo> Vehiculos { get; set; }
    public DbSet<Parqueo> Parqueos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(v => v.Placa);
            entity.Property(v => v.Placa).HasMaxLength(6);
            entity.Property(v => v.TipoVehiculo).HasConversion<string>();
        });

        modelBuilder.Entity<Parqueo>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.ValorCobrado).HasColumnType("decimal(18,2)");
            entity.HasOne(p => p.Vehiculo)
                .WithMany()
                .HasForeignKey("VehiculoPlaca");
        });
    }
}