using backend.Models;
using database.Repositories;

namespace backend.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _HotelRepository;

    public HotelService(IHotelRepository HotelRepository)
    {
        _HotelRepository = HotelRepository;
    }

    public async Task<IEnumerable<Hotel>> GetAllHotels()
    {
        var HotelEntities = await _HotelRepository.GetAllHotelsAsync();
        return HotelEntities.Select(e => MapToModel(e));
    }

    public async Task<Hotel?> GetHotelById(int id)
    {
        var HotelEntity = await _HotelRepository.GetHotelByIdAsync(id);
        return HotelEntity != null ? MapToModel(HotelEntity) : null;
    }

    // public async Task<Hotel> AddHotel(string text)
    // {
    //     var HotelEntity = await _HotelRepository.AddHotelAsync(text);
    //     return MapToModel(HotelEntity);
    // }

    private static Hotel MapToModel(database.Entities.HotelEntity entity)
    {
        return new Hotel
        {
            Id = entity.Id,
            Name = entity.Name,
            CheckInTime = entity.CheckInTime,
            CheckOutTime = entity.CheckOutTime,
        };
    }
}