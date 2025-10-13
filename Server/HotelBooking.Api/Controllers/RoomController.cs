using HotelBooking.Application.Interfaces;
using HotelBooking.Domain.Entities;
using HotelBooking.Shared.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers;
[ApiController]
[Route("/api/rooms")]
public class RoomController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsAsync()
    {
        var rooms =await _roomService.GetAllAsync();
        return Ok(rooms);
            
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> GetRoomIdAsync(Guid id)
    {
        var room = await _roomService.GetByIdAsync(id);
        return Ok(room);
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoomAsync([FromBody] RoomInputDto roomInput)
    {
        var room = await _roomService.CreateAsync(roomInput);
        return Ok(room);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateRoomAsync(Guid id, [FromBody] RoomInputDto roomInput)
    {
         await _roomService.UpdateAsync(id, roomInput);
         return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteRoomAsync(Guid id)
    {
        await _roomService.DeleteAsync(id);
        return NoContent();
    }
    
}