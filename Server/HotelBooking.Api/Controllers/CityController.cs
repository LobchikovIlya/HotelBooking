using AutoMapper;
using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;
[ApiController]
[Route("api/cities")]
public class CityController : ControllerBase
{
    private readonly ICityService _cityService;

    public CityController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CityDto>>> GetAllAsync()
    {
        var cities = await _cityService.GetAllAsync();
        return Ok(cities);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CityDto>> GetByIdAsync(Guid id)
    {
        var city = await _cityService.GetByIdAsync(id);
        return Ok(city);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> PostAsync([FromBody] CityInputDto input)
    {
        var cityId = await _cityService.CreateAsync(input);
        return Ok(cityId);

    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> PutAsync(Guid id, [FromBody] CityInputDto input)
    {

         await _cityService.UpdateAsync(id, input);
         return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        await _cityService.DeleteAsync(id);
        return NoContent();
    }

}
