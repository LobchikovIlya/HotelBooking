namespace HotelBooking.Domain.Entities;

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HotelId { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }

    public Hotel Hotel { get; set; } 
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}