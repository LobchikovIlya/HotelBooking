using AutoMapper;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Validators;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly RoomInputDtoValidator _roomInputDtoValidator;
    private readonly IMapper _mapper;

    public RoomService(IRoomRepository roomRepository, RoomInputDtoValidator roomInputDtoValidator, IMapper mapper)
    {
        _roomRepository = roomRepository;
        _roomInputDtoValidator = roomInputDtoValidator;
        _mapper = mapper;
    }

    public async Task<List<RoomDto>> GetAllAsync()
    {
        var rooms = await _roomRepository.GetAllAsync();
        var roomsDto = _mapper.Map<List<RoomDto>>(rooms);
        return roomsDto;
    }

    public async Task<RoomDto> GetByIdAsync(Guid id)
    {
        var room = await _roomRepository.GetByIdAsync(id);

        if (room == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }

        var roomDto = _mapper.Map<RoomDto>(room);
        return roomDto;
    }

    public async Task<Guid> CreateAsync(RoomInputDto input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        _roomInputDtoValidator.ValidateAndThrow(input);
        var room = _mapper.Map<Room>(input);
        var id = await _roomRepository.AddAsync(room);
        return id;
    }

    public async Task UpdateAsync(Guid id, RoomInputDto input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        var existingRoom = await _roomRepository.GetByIdAsync(id);
        if (existingRoom == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }

        var result = _roomInputDtoValidator.Validate(input);
        if (!result.IsValid)
        {
            throw new BadRequestException(result.Errors.Select(error => error.ErrorMessage).ToArray());
        }

        _mapper.Map(input, existingRoom);
        await _roomRepository.UpdateAsync(existingRoom);
    }

    public async Task DeleteAsync(Guid id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null)
        {
            throw new KeyNotFoundException($"Room with id: {id} was not found");
        }

        await _roomRepository.DeleteAsync(room);
    }
}