using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;
[ApiController]
[Route("api/hotel")]
public class HotelController : ControllerBase
{
    private readonly IHotelService _hotelService;

    public HotelController(IHotelService hotelService)
    {
      _hotelService = hotelService;  
    }

    [HttpGet]
    public  async Task<ActionResult<IEnumerable<HotelDto>>> GetAsync()
    {
        var hotels = await _hotelService.GetAllAsync();
     
        return hotels;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<HotelDto>> GetByIdAsync(Guid id)
    {
        var hotel = await _hotelService.GetByIdAsync(id);
        return hotel;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> PostAsync([FromBody]HotelInputDto input)
    {
       
        var hotelId = await _hotelService.CreateAsync(input);
       
         return Ok(hotelId);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> PutAsync(Guid id, [FromBody] HotelInputDto input)
    {
        var hotel = await _hotelService.GetByIdAsync(id);
       
        await _hotelService.UpdateAsync(id, input);
        return Ok(hotel.Id);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteAsync(Guid id)
    {
        var hotel = await _hotelService.GetByIdAsync(id);
      
        await _hotelService.DeleteAsync(id);
        return NoContent();
    }
    
    
}