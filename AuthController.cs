using Microsoft.AspNetCore.Mvc;
using CloudScale.Models;
using CloudScale.Services;

namespace CloudScale.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var token = _authService.Login(request.Email, request.Password);
        return Ok(new { token });
    }
}