using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Interfaces;

public interface ICityService
{
    Task <List<CityDto>> GetAllAsync();
    Task <CityDto> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(CityInputDto city);
    Task UpdateAsync(Guid id, CityInputDto city);
    Task DeleteAsync(Guid id);



}
