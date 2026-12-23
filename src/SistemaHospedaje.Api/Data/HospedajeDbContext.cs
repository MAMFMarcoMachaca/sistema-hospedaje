using Microsoft.EntityFrameworkCore;
using SistemaHospedaje.Api.Models;

namespace SistemaHospedaje.Api.Data;

public class HospedajeDbContext : DbContext
{
    public HospedajeDbContext(
        DbContextOptions<HospedajeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Habitacion> Habitaciones => Set<Habitacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Habitacion>(entity =>
        {
            entity.ToTable("Habitaciones", "dbo");

            entity.HasKey(h => h.HabitacionId);

            entity.HasIndex(h => h.Numero).IsUnique();

            entity.Property(h => h.Tipo)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(h => h.PrecioNoche)
                .HasPrecision(10, 2);

            entity.Property(h => h.Estado)
                .HasMaxLength(20)
                .IsRequired();
        });
    }
}
