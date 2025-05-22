using Microsoft.EntityFrameworkCore;

namespace backend.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Hotel> hotel { get; set; } = null!;
    public DbSet<AmenityType> amenity_type { get; set; } = null!;
    public DbSet<AmenityInHotel> amenity_in_hotel { get; set; } = null!;
    public DbSet<FacilityType> facility_type { get; set; } = null!;
    //TODO za nic nie dziala te price_analytics, nie wiem oco chodzi, chyba ze nie ma primary key
    // public DbSet<PriceAnalytics> price_analytics {get; set;} = null!;
    public DbSet<RoomStandard> room_standard { get; set; } = null!;
    public DbSet<RoomType> room_type { get; set; } = null!;
    public DbSet<RoomFacility> room_facility { get; set; } = null!;
    public DbSet<ExtrasType> extras_type { get; set; } = null!;
    public DbSet<Reservation> reservation { get; set; } = null!;
    public DbSet<ReservationsExtra> reservations_extra { get; set; } = null!;
    public DbSet<Room> room { get; set; } = null!;
    public DbSet<Price> price { get; set; } = null!;
    public DbSet<Client> client { get; set; } = null!;
    public DbSet<Person> person { get; set; } = null!;
    public DbSet<Company> company { get; set; } = null!;
    public DbSet<ContactInformationField> contact_information_field { get; set; } = null!;
    public DbSet<ContactInformation> contact_information { get; set; } = null!;
    public DbSet<ContactInformationType> contact_information_type { get; set; } = null!;
    public DbSet<Employee> employee { get; set; } = null!;
    public DbSet<GuestHistory> guest_history { get; set; } = null!;
    public DbSet<RoomStatus> room_status { get; set; } = null!;

    // TODO fix these tabales - problem - incompatible key
    // public DbSet<ClientAnalytics> client_analitycs { get; set; } = null!;
    // public DbSet<Payment> payment { get; set; } = null!;
    // public DbSet<PaymentAnalytics> payment_analytics { get; set; } = null!;
    // public DbSet<PaymentMethod> payment_method { get; set; } = null!;
    // public DbSet<ReservationState> reservation_state { get; set; } = null!;
    // public DbSet<ReservationStateChronology> reservation_state_chronology { get; set; } = null!;

    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     base.OnModelCreating(modelBuilder);
    // }
}