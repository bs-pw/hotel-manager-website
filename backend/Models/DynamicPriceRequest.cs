
namespace backend.Models
{
    public class DynamicPriceRequest
    {
        public int RoomTypeId { get; set; }
        public required DateTime StartDate { get; set; }
        public required DateTime EndDate { get; set; }
    }
}
