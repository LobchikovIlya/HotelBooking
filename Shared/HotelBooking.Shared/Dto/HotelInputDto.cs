namespace HotelBooking.Shared.Dto;

public class HotelInputDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CityId { get; set; }
}
