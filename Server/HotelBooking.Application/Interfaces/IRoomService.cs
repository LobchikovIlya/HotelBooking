using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Interfaces;

public interface IRoomService 
{
    Task<List<RoomDto>> GetAllAsync();
    Task<RoomDto> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(RoomInputDto input);
    Task UpdateAsync(Guid id, RoomInputDto input);
    Task DeleteAsync(Guid id);
}