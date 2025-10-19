namespace HotelBooking.Shared.Dto;

public class CityWithHotelsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<HotelDto> Hotels { get; set; } = new();
}
