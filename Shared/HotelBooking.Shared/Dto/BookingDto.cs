namespace HotelBooking.Shared.Dto;

public class BookingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid RoomId { get; set; }
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }

    // Дополнительно можно показать информацию о комнате и пользователе
    public decimal RoomPrice { get; set; }
    public int RoomCapacity{ get; set; }
}