namespace Bakheel.Infrastructure;


using Microsoft.EntityFrameworkCore;
using Bakheel.Entities;
using Bakheel.Domain.Entities;



public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     if (!optionsBuilder.IsConfigured)
    //     {
    //         optionsBuilder.UseNpgsql("Host=localhost;Database=bakheel;Username=dev;Password=12345678");
    //     }
    // }

    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<VehicleEntity> Vehicles { get; set; } = null!;
    public DbSet<VehicleTypeEntity> VehicleTypes { get; set; } = null!;
    public DbSet<RentalEntity> Rentals { get; set; } = null!;
    public DbSet<VehicleMaintenanceEntity> VehicleMaintenances { get; set; } = null!;
}
