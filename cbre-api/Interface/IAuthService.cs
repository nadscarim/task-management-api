using System.Security.Claims;
using cbre_api.DTOs;

namespace cbre_api.Services;

public interface IAuthService
{
    Task<ServiceResult<string>> RegisterAsync(RegisterRequest request);
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request);
    Task<ServiceResult<AuthResponse>> GoogleLoginAsync(GoogleLoginRequest request);
    Task<ServiceResult<bool>> LogoutAsync(ClaimsPrincipal user);
}