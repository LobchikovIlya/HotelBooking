namespace HotelBooking.Domain.Entities;

public class City
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public ICollection<Hotel> Hotels { get; set; } = new List<Hotel>();
}
