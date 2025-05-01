using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Hotel> hotel {get; set;} = null!;
    public DBSet<Client> client {get; set;} = null!;
    public DBSet<SystemUser> system_user {get; set;} = null!;
    public DBSet<GuestHistory> guest_history {get; set;} = null!;
    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     base.OnModelCreating(modelBuilder);
    // }
}