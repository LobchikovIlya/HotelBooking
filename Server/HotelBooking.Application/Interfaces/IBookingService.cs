using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Interfaces;

public interface IBookingService
{
    Task <List<BookingDto>> GetAllAsync();
    Task <List<BookingDto>> GetUserBookingAsync(Guid userId);
    Task <BookingDto?> GetByIdAsync(Guid id);
    Task<Guid>CreateAsync(BookingInputDto booking);
    
    Task UpdateAsync(Guid id,BookingInputDto booking);
    Task DeleteAsync(Guid id);
    
}