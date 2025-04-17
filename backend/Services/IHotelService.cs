using backend.Models;

namespace backend.Services;

//interface, only  a "contract"- what methods can be called on HotelService
public interface IHotelService
{
    Task<IEnumerable<Hotel>> GetAllHotels();
    Task<Hotel?> GetHotelById(int id);
    // Task<Hotel> AddHotel(string name);
}