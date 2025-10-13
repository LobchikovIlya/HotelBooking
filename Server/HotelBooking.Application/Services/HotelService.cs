using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;


namespace HotelBooking.Application.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _repository;

    public HotelService(IHotelRepository repository)
    {
        _repository = repository;
    }
    public async  Task<List<HotelDto>> GetAllAsync()
    {
        var hotels= await _repository.GetAllAsync();
        var hotelDtos = hotels.Select(h => new HotelDto
        {
            Id = h.Id,
            Name = h.Name,
            Address = h.Address,
            Description = h.Description,
            RoomCount = h.Rooms?.Count ?? 0
        }).ToList();
        return hotelDtos;
        
    }

    public async Task<HotelDto> GetByIdAsync(Guid id)
    {
        var hotelDto =(await _repository.GetAllAsync())
            .Where(h => h.Id == id)
            .Select(h => new HotelDto
            {
            Id = h.Id,
            Address = h.Address,
            Description = h.Description,
            Name = h.Name,
            RoomCount = h.Rooms?.Count ?? 0
        })
            .FirstOrDefault();
        if(hotelDto == null)
        {
            throw new KeyNotFoundException($"Hotel with id: {id} was not found");
        };
        return hotelDto;
    }

    public async Task<Guid> CreateAsync(HotelInputDto input)
    {
        var hotel = new Hotel
        {
            Name = input.Name,
            Address = input.Address,
            Description = input.Description,
        };
       var id =await _repository.AddAsync(hotel);
       return id;
        

    }

    public async Task UpdateAsync(Guid id, HotelInputDto input)
    {
        var existingHotel =await _repository.GetByIdAsync(id);
        if (existingHotel == null)
        {
            throw new KeyNotFoundException($"Hotel with id: {id} was not found");
        }
        existingHotel.Name = input.Name;
        existingHotel.Address = input.Address;
        existingHotel.Description = input.Description;
        
        await _repository.UpdateAsync(existingHotel);

    }

    public async  Task DeleteAsync(Guid id)
    {
        var existingHotel =await _repository.GetByIdAsync(id);
        if (existingHotel == null)
        {
            throw new KeyNotFoundException($"Hotel with id: {id} was not found");
        }
        await _repository.DeleteAsync(existingHotel);
    }
}