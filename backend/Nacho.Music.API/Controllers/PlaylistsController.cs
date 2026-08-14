using Microsoft.AspNetCore.Mvc;
using Nacho.Music.BLL.Interfaces;

namespace Nacho.Music.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistService _playlistService;

    public PlaylistsController(IPlaylistService playlistService)
    {
        _playlistService = playlistService;
    }

    // TODO: Implementar endpoints
}
