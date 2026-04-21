using apbd_s34366_cw6.Models;
using Microsoft.AspNetCore.Mvc;

namespace apbd_s34366_cw6.Controllers;

[ApiController]
[Route("api/[Controller]")]

public class RoomsController : ControllerBase
{
    private readonly DataStorage _storage;

    public RoomsController(DataStorage storage)
    {
        _storage = storage;
    }

    [HttpGet]
    public IActionResult GetRooms()
    {
        return Ok(_storage.Rooms);
    }

    [HttpPost]
    public IActionResult CreateRoom(Room room)
    {
        room.Id = _storage.Rooms.Count > 0 ? _storage.Rooms.Max(r => r.Id) + 1 : 1;
        _storage.Rooms.Add(room);
        return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, Room updatedRoom)
    {
        var room = _storage.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        
        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = _storage.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) 
            return NotFound();
        
        _storage.Rooms.Remove(room);
        
        return NoContent();
    }
}
