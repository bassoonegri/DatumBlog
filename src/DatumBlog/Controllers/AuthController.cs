using DatumBlog.Application.Services;
using Microsoft.AspNetCore.Mvc;
using AuthLoginRequest = DatumBlog.Application.Dtos.LoginRequest;
using AuthRegisterRequest = DatumBlog.Application.Dtos.RegisterRequest;

namespace DatumBlog.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRegisterRequest req)
    {
        var result = await _auth.RegisterAsync(req);
        return result.IsSuccess
            ? Created($"/users/{result.Value!.Id}", new { result.Value!.Id, result.Value!.UserName })
            : BadRequest(new { error = result.ErrorMessage });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthLoginRequest req)
    {
        var result = await _auth.LoginAsync(req);
        return result.IsSuccess ? Ok(new { token = result.Value }) : Unauthorized();
    }
}
