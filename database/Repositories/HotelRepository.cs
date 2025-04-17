using database.Context;
using database.Entities;
using Microsoft.EntityFrameworkCore;

namespace database.Repositories;

public interface IHotelRepository
{
    Task<List<HotelEntity>> GetAllHotelsAsync();
    Task<HotelEntity?> GetHotelByIdAsync(int id);
    // Task<HotelEntity> AddHotelAsync(string text);
}

public class HotelRepository : IHotelRepository
{
    private readonly AppDbContext _context;

    public HotelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<HotelEntity>> GetAllHotelsAsync()
    {
        return await _context.Hotels
            .OrderByDescending(m => m.Id)
            .ToListAsync();
    }

    public async Task<HotelEntity?> GetHotelByIdAsync(int id)
    {
        return await _context.Hotels.FindAsync(id);
    }

    // public async Task<HotelEntity> AddHotelAsync(string name, TimeOnly cin, TimeOnly cout)
    // {
    //     var Hotel = new HotelEntity
    //     {
    //         Name = name,
    //         CheckInTime = cin,
    //         CheckOutTime = cout

    //     };

    //     _context.Hotels.Add(Hotel);
    //     await _context.SaveChangesAsync();
    //     return Hotel;
    // }

}