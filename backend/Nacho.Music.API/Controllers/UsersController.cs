using Microsoft.AspNetCore.Mvc;
using Nacho.Music.BLL.Interfaces;

namespace Nacho.Music.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // TODO: Implementar endpoints
}
