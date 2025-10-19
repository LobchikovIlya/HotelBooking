using AutoMapper;
using HotelBooking.Application.Interfaces;
using HotelBooking.Application.Validators;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;

namespace HotelBooking.Application.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;
    private readonly IMapper _mapper;
    private readonly CityInputDtoValidator _cityInputDtoValidator;

    public CityService(ICityRepository cityRepository, IMapper mapper, CityInputDtoValidator cityInputDtoValidator)
    {
        _cityRepository = cityRepository;
        _mapper = mapper;
        _cityInputDtoValidator = cityInputDtoValidator;
    }

    public async Task<List<CityDto>> GetAllAsync()
    {
        var cities = await _cityRepository.GetAllAsync();
        var citiesDto = _mapper.Map<List<CityDto>>(cities);
        return citiesDto;
    }

    public async Task<CityDto> GetByIdAsync(Guid id)
    {
        var city = await _cityRepository.GetByIdAsync(id);
        if (city == null)
        {
            throw new KeyNotFoundException("City not found");
        }

        var cityDto = _mapper.Map<CityDto>(city);
        return cityDto;
    }

    public async Task<Guid> CreateAsync(CityInputDto city)
    {
        if (city == null)
        {
            throw new ArgumentNullException(nameof(city));
        }

        _cityInputDtoValidator.ValidateAndThrow(city);
        var cityEntity = _mapper.Map<City>(city);
        var id = await _cityRepository.AddAsync(cityEntity);
        return id;
    }

    public async Task UpdateAsync(Guid id, CityInputDto city)
    {
        var cityEntity = await _cityRepository.GetByIdAsync(id);
        if (cityEntity == null)
        {
            throw new KeyNotFoundException("City not found");
        }

        _cityInputDtoValidator.ValidateAndThrow(city);
        _mapper.Map(city, cityEntity);
        await _cityRepository.UpdateAsync(cityEntity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var city = await _cityRepository.GetByIdAsync(id);
        if (city == null)
        {
            throw new KeyNotFoundException("City not found");
        }

        await _cityRepository.DeleteAsync(city);
    }
}
