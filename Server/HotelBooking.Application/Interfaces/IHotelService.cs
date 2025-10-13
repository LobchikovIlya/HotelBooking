using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Interfaces;

public interface IHotelService
{
    Task<List<HotelDto>> GetAllAsync();
    Task<HotelDto> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(HotelInputDto input);
    Task UpdateAsync(Guid id, HotelInputDto input);
    Task DeleteAsync(Guid id);
}