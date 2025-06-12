using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public class AppDbContext : DbContext
{

    public DbSet<ClientAnalytics> client_analytics { get; set; } = null!;
    public DbSet<PaymentAnalytics> payment_analytics { get; set; } = null!;
    public DbSet<PriceAnalytics> price_analytics { get; set; } = null!;
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<AmenityInHotel> amenity_in_hotel { get; set; } = null!;
    public DbSet<AmenityType> amenity_type { get; set; } = null!;
    public DbSet<AppUser> app_user { get; set; } = null!;
    public DbSet<Client> client_t { get; set; } = null!;
    public DbSet<Company> company_t { get; set; } = null!;
    public DbSet<ContactInformation> contact_information { get; set; } = null!;
    public DbSet<ContactInformationField> contact_information_field { get; set; } = null!;
    public DbSet<ContactInformationType> contact_information_type { get; set; } = null!;
    public DbSet<Employee> employee { get; set; } = null!;
    public DbSet<ExtrasType> extras_type { get; set; } = null!;
    public DbSet<FacilityType> facility_type { get; set; } = null!;
    public DbSet<GuestHistory> guest_history { get; set; } = null!;
    public DbSet<Hotel> hotel { get; set; } = null!;
    public DbSet<Payment> payment { get; set; } = null!;
    public DbSet<PaymentMethod> payment_method { get; set; } = null!;
    public DbSet<Person> person_t { get; set; } = null!;
    public DbSet<PreferredLanguage> preferred_language { get; set; } = null!;
    public DbSet<Price> price { get; set; } = null!;
    public DbSet<Reservation> reservation { get; set; } = null!;
    public DbSet<ReservationState> reservation_state { get; set; } = null!;
    public DbSet<ReservationStateChronology> reservation_state_chronology { get; set; } = null!;
    public DbSet<ReservationsExtra> reservations_extra { get; set; } = null!;
    public DbSet<Room> room { get; set; } = null!;
    public DbSet<RoomFacility> room_facility { get; set; } = null!;
    public DbSet<RoomStandard> room_standard { get; set; } = null!;
    public DbSet<RoomStatus> room_status { get; set; } = null!;
    public DbSet<RoomType> room_type { get; set; } = null!;
    public DbSet<UserType> user_type { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Additional configuration needed to make composite keys work
        modelBuilder.Entity<ReservationStateChronology>()
            .HasKey(e => new { e.ChronologyId, e.ReservationReservationId });

        modelBuilder.Entity<ReservationStateChronology>()
            .Property(e => e.ChronologyId)
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<ReservationStateChronology>()
            .HasOne(e => e.Reservation)
            .WithMany()
            .HasForeignKey(e => e.ReservationReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReservationStateChronology>()
            .HasOne(e => e.ReservationState)
            .WithMany()
            .HasForeignKey(e => e.ReservationStateStateId)
            .OnDelete(DeleteBehavior.Cascade);

        
        modelBuilder.Entity<PriceAnalytics>()
            .HasKey(e => new { e.RoomTypeId, e.Month, e.Year });

        modelBuilder.Entity<PaymentAnalytics>()
            .HasKey(e => new { e.PaymentMethodId, e.Month, e.Year });

        modelBuilder.Entity<ClientAnalytics>()
            .HasKey(e => new { e.ClientId, e.Year, e.Month });

        modelBuilder.Entity<PaymentAnalytics>()
            .HasOne(e => e.PaymentMethod)
            .WithMany()
            .HasForeignKey(e => e.PaymentMethodId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}