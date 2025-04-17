using Microsoft.EntityFrameworkCore;
using database.Entities;

namespace database.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<HotelEntity> Hotels {get; set;} = default!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure HotelEntity
        modelBuilder.Entity<HotelEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.CheckInTime).IsRequired();
            entity.Property(e => e.CheckOutTime).IsRequired();
        });

        // Seed initial data
        modelBuilder.Entity<HotelEntity>().HasData(
            new HotelEntity
            {
                Id = 1,
                Name = "Paradiso",
                CheckInTime = "10:00",
                CheckOutTime = "8:00",

            }
        );
    }
}