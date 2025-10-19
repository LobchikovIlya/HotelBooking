using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces;

public interface IBookingRepository
{
    Task <List<Booking>> GetAllAsync();
    Task <Booking?> GetByIdAsync(Guid id);
    Task <List<Booking>> GetByUserIdAsync(Guid userId);
    Task<Guid>AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Booking booking);
    Task<bool> AnyOverlappingAsync(Guid roomId, DateTimeOffset checkIn, DateTimeOffset checkOut);
}