using cbre_api.DTOs;
using cbre_api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cbre_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return result.Succeeded
            ? Ok(new { message = result.Data })
            : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return result.Succeeded ? Ok(result.Data) : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpPost("google")]
    public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request)
    {
        var result = await _authService.GoogleLoginAsync(request);
        return result.Succeeded ? Ok(result.Data) : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var result = await _authService.LogoutAsync(User);
        return result.Succeeded ? NoContent() : ToErrorResponse(result.ErrorType, result.Errors);
    }

    private IActionResult ToErrorResponse(ServiceErrorType errorType, IEnumerable<string> errors)
    {
        var payload = new { message = string.Join(" ", errors) };
        return errorType switch
        {
            ServiceErrorType.Unauthorized => Unauthorized(payload),
            ServiceErrorType.ValidationFailed => BadRequest(payload),
            ServiceErrorType.NotFound => NotFound(payload),
            ServiceErrorType.Conflict => Conflict(payload),
            _ => StatusCode(500, payload)
        };
    }
}