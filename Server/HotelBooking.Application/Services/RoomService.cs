using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }
    
    public async Task<List<RoomDto>> GetAllAsync()
    {
        var rooms =await _roomRepository.GetAllAsync();
        var roomsDto =  rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            HotelId = r.HotelId,
            PricePerNight = r.PricePerNight,
            Capacity = r.Capacity,
        }).ToList();
        return roomsDto;
    }

    public async Task<RoomDto> GetByIdAsync(Guid id)
    {
        var roomDto =( await _roomRepository.GetAllAsync())
            .Where(r =>r.Id == id)
            .Select(r => new RoomDto
            {
            Id = r.Id,
            HotelId = r.HotelId,
            PricePerNight = r.PricePerNight,
            Capacity = r.Capacity
        })
            .FirstOrDefault();
        if (roomDto == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }
        return roomDto;
    }

    public async Task<Guid> CreateAsync(RoomInputDto input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        var room = new Room
        {
            HotelId = input.HotelId,
            PricePerNight = input.PricePerNight,
            Capacity = input.Capacity,
        };
        var id = await _roomRepository.AddAsync(room);
        return id;
    }

    public async  Task UpdateAsync(Guid id, RoomInputDto input)
    {
        var existingRoom = await _roomRepository.GetByIdAsync(id);
        if (existingRoom == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }

        existingRoom.HotelId = input.HotelId;
        existingRoom.PricePerNight = input.PricePerNight;
        existingRoom.Capacity = input.Capacity;
        
        await _roomRepository.UpdateAsync(existingRoom);
    }

    public async  Task DeleteAsync(Guid id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }
       await _roomRepository.DeleteAsync(room);
    }
}