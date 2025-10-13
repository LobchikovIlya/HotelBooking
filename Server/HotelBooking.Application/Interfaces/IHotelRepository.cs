using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces;

public interface IHotelRepository
{
    Task<List<Hotel>> GetAllAsync();
    Task<Hotel?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(Hotel hotel);
    Task UpdateAsync( Hotel hotel);
    Task DeleteAsync(Hotel hotel);
}