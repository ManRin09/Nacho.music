using Microsoft.AspNetCore.Mvc;
using Nacho.Music.BLL.Interfaces;

namespace Nacho.Music.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    public SongsController(ISongService songService)
    {
        _songService = songService;
    }

    // TODO: Implementar endpoints
}
