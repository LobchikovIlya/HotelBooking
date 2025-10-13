namespace HotelBooking.Shared.Dto;

public class RoomInputDto
{
    public Guid HotelId { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
}