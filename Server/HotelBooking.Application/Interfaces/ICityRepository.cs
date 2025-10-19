using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Interfaces;

public interface ICityRepository
{
    Task<List<City>> GetAllAsync();
    Task<City?> GetByIdAsync(Guid id);
    Task<Guid> AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(City city);

}
