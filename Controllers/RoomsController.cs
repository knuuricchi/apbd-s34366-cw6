using Microsoft.AspNetCore.Mvc;

namespace apbd_s34366_cw6.Controllers;

[ApiController]
[Route("apbd-cw6/[Controller]")]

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
}
