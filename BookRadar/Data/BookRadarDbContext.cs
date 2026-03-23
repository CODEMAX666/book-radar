using BookRadar.Models;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Data;

public class BookRadarDbContext : DbContext
{
    public BookRadarDbContext(DbContextOptions<BookRadarDbContext> options)
        : base(options)
    {
    }

    public DbSet<HistorialBusqueda> HistorialBusquedas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HistorialBusqueda>(entity =>
        {
            entity.ToTable("HistorialBusquedas", t =>
            {
                t.HasCheckConstraint("CK_HistorialBusquedas_AnioPublicacion",
                    "[AnioPublicacion] IS NULL OR [AnioPublicacion] > 0");
            });

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Autor)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Titulo)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.AnioPublicacion)
                .IsRequired(false);

            entity.Property(e => e.Editorial)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.FechaConsulta)
                .HasColumnType("datetime2(7)")
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(e => e.Autor)
                .HasDatabaseName("IX_HistorialBusquedas_Autor");

            entity.HasIndex(e => e.FechaConsulta)
                .HasDatabaseName("IX_HistorialBusquedas_FechaConsulta")
                .IsDescending();
        });
    }
}
