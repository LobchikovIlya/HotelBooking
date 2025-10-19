namespace HotelBooking.Shared.Dto;

public class HotelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RoomCount { get; set; }
    public Guid CityId { get; set; }
}
