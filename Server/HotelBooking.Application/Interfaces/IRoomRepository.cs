using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(Room room);
    Task UpdateAsync( Room room);
    Task DeleteAsync(Room room);
    
}