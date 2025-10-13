namespace HotelBooking.Shared.Dto;

public class BookingInputDto
{
    public Guid UserId { get; set; }
    public Guid RoomId { get; set; }
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }
}