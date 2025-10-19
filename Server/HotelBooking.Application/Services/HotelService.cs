using AutoMapper;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Validators;
using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;
using HotelBooking.Shared.Dto;


namespace HotelBooking.Application.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _repository;
    private readonly HotelInputDtoValidator _hotelInputDtoValidator;
    private readonly IMapper _mapper;

    public HotelService(IHotelRepository repository, HotelInputDtoValidator hotelInputDtoValidator, IMapper mapper)
    {
        _repository = repository;
        _hotelInputDtoValidator = hotelInputDtoValidator;
        _mapper = mapper;
    }
    public async  Task<List<HotelDto>> GetAllAsync()
    {
        var hotels= await _repository.GetAllAsync();
        var hotelDtos = _mapper.Map<List<HotelDto>>(hotels);
       
        return hotelDtos;
        
    }

    public async Task<HotelDto> GetByIdAsync(Guid id)
    {
        var hotel = await _repository.GetByIdAsync(id);
        if (hotel == null)
        {
            throw new KeyNotFoundException("Hotel Not Found");
        }
        var hotelDto = _mapper.Map<HotelDto>(hotel);
        
        return hotelDto;
    }

    public async Task<Guid> CreateAsync(HotelInputDto input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        _hotelInputDtoValidator.ValidateAndThrow(input);
        var hotel = _mapper.Map<Hotel>(input);
        var id =await _repository.AddAsync(hotel);
        
        return id;
    }

    public async Task UpdateAsync(Guid id, HotelInputDto input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input));
        }
        var existingHotel =await _repository.GetByIdAsync(id);
        if (existingHotel == null)
        {
            throw new KeyNotFoundException($"Hotel with id: {id} was not found");
        }
        _hotelInputDtoValidator.ValidateAndThrow(input);
        _mapper.Map(input, existingHotel);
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