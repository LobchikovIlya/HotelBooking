using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;
[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetAllAsync()
    {
        var bookings = await _bookingService.GetAllAsync();
        return Ok(bookings);
    }

    [HttpGet("{id:guid}", Name = "GetBookingById")]
    public async Task<ActionResult<BookingDto>> GetByIdAsync(Guid id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        return Ok(booking);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> PostAsync([FromBody] BookingInputDto booking)
    {
        var bookingId = await _bookingService.CreateAsync(booking);
        var bookingDto = await _bookingService.GetByIdAsync(bookingId);
        return CreatedAtRoute("GetBookingById", new { id = bookingId }, bookingDto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Booking>> PutAsync(Guid id, [FromBody] BookingInputDto booking)
    { 
        await _bookingService.UpdateAsync(id, booking);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Booking>> DeleteAsync(Guid id)
    {
        await _bookingService.DeleteAsync(id);
        return NoContent();
    }
}