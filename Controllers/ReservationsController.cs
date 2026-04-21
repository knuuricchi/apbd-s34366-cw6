using Microsoft.AspNetCore.Mvc;
using apbd_s34366_cw6.Models;

namespace apbd_s34366_cw6.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ReservationsController : ControllerBase
{
    private readonly DataStorage _storage;

    public ReservationsController(DataStorage storage)
    {
        _storage = storage;
    }

    [HttpGet]
    public IActionResult GetReservations()
    {
        return Ok(_storage.Reservations);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        if (reservation.EndTime <= reservation.StartTime)
        {
            return BadRequest("EndTime must be greater than StartTime.");
        }
        reservation.Id = _storage.Reservations.Count > 0 ? _storage.Reservations.Max(r => r.Id) + 1 : 1;
        _storage.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetReservations), new { id = reservation.Id }, reservation);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, Reservation updatedRes)
    {
        var res = _storage.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) 
            return NotFound();

        if (updatedRes.EndTime <= updatedRes.StartTime) 
            return BadRequest("EndTime must be greater than StartTime.");

        res.RoomId = updatedRes.RoomId;
        res.OrganizerName = updatedRes.OrganizerName;
        res.Topic = updatedRes.Topic;
        res.Date = updatedRes.Date;
        res.StartTime = updatedRes.StartTime;
        res.EndTime = updatedRes.EndTime;
        res.Status = updatedRes.Status;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = _storage.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)  
            return NotFound();
        _storage.Reservations.Remove(reservation);
        
        return NoContent();
    }
}