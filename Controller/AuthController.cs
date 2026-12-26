using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    public AuthController(IUserService userService)
    {
        _userService = userService;
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDTO request, CancellationToken cancellationToken)
    {
        var result = await _userService.RegisterUserAsync(request, cancellationToken);

        return CreatedAtAction(nameof(Register), new { id = result.UserID }, result);
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDTO request, CancellationToken cancellationToken)
    {
        var result = await _userService.LoginAsync(request, cancellationToken);

        return Ok(result);
    }
}