using APBD_Task07.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_Task07.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pc> Pcs { get; set; }

    public DbSet<Component> Components { get; set; }

    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    public DbSet<ComponentType> ComponentTypes { get; set; }

    public DbSet<PcComponent> PcComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PcComponent>()
            .HasKey(pc => new { pc.PcId, pc.ComponentCode });

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Pc)
            .WithMany(p => p.PcComponents)
            .HasForeignKey(pc => pc.PcId);

        modelBuilder.Entity<PcComponent>()
            .HasOne(pc => pc.Component)
            .WithMany(c => c.PcComponents)
            .HasForeignKey(pc => pc.ComponentCode);
    }
}