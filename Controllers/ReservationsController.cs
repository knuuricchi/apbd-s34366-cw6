using Microsoft.AspNetCore.Mvc;
namespace apbd_s34366_cw6.Controllers;

[ApiController]
[Route("apbd-cw6/[Controller]")]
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
}