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

}