using Application.Features.Auth.Users.Commands.RegisterCommand;
using Application.Features.Auth.Users.Commands.UserLoginCommand;
using AtomCore.RestAPI;
using Microsoft.AspNetCore.Mvc;

namespace RestAPI.Controllers;

public class AuthorizationController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await Sender.Send(command);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromForm] RegisterCommand command)
    {
        var result = await Sender.Send(command);
        return Ok(result);
    }
}