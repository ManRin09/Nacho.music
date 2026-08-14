using Microsoft.AspNetCore.Mvc;
using Nacho.Music.BLL.Interfaces;

namespace Nacho.Music.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JamRoomsController : ControllerBase
{
    private readonly IJamRoomService _jamRoomService;

    public JamRoomsController(IJamRoomService jamRoomService)
    {
        _jamRoomService = jamRoomService;
    }

    // TODO: Implementar endpoints
}
