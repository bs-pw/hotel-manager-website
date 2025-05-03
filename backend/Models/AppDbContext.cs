using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Hotel> hotel {get; set;} = null!;
    public DbSet<AmenityType> amenity_type {get; set;} = null!;
    public DbSet<AmenityInHotel> amenity_in_hotel {get; set;} = null!;
    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     base.OnModelCreating(modelBuilder);
    // }
}