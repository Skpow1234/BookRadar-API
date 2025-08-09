using BookRadar.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<HistorialBusqueda> HistorialBusquedas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HistorialBusqueda>(entity =>
        {
            entity.ToTable("HistorialBusqueda");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Autor)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Titulo)
                .IsRequired()
                .HasMaxLength(400);
            entity.Property(e => e.Editorial)
                .HasMaxLength(200);
            entity.Property(e => e.FechaConsulta)
                .IsRequired();
        });
    }
}


