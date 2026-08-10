using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using cbre_api.DTOs;
using cbre_api.Models;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;

namespace cbre_api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _config;
    private readonly IRevokedTokenRepository _revokedTokenRepository;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService,
        IConfiguration config,
        IRevokedTokenRepository revokedTokenRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _config = config;
        _revokedTokenRepository = revokedTokenRepository;
    }

    public async Task<ServiceResult<string>> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return ServiceResult<string>.Fail(
                ServiceErrorType.ValidationFailed,
                result.Errors.Select(e => e.Description).ToArray());

        return ServiceResult<string>.Success("User registered successfully.");
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Unauthorized, "Invalid credentials.");

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!signInResult.Succeeded)
            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Unauthorized, "Invalid credentials.");

        return ServiceResult<AuthResponse>.Success(await BuildAuthResponseAsync(user));
    }

    public async Task<ServiceResult<AuthResponse>> GoogleLoginAsync(GoogleLoginRequest request)
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _config["Google:ClientId"]! }
            };
            payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);
        }
        catch (InvalidJwtException)
        {
            return ServiceResult<AuthResponse>.Fail(ServiceErrorType.Unauthorized, "Invalid Google token.");
        }

        var user = await _userManager.FindByEmailAsync(payload.Email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = payload.Email,
                Email = payload.Email,
                EmailConfirmed = payload.EmailVerified
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return ServiceResult<AuthResponse>.Fail(
                    ServiceErrorType.ValidationFailed,
                    createResult.Errors.Select(e => e.Description).ToArray());
        }

        return ServiceResult<AuthResponse>.Success(await BuildAuthResponseAsync(user));
    }

    private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenService.CreateToken(user, roles);
        var expiryMinutes = int.Parse(_config["Jwt:ExpiryMinutes"]!);

        return new AuthResponse(token, user.Email!, DateTime.UtcNow.AddMinutes(expiryMinutes));
    }

    public async Task<ServiceResult<bool>> LogoutAsync(ClaimsPrincipal user)
{
    var jti = user.FindFirstValue(JwtRegisteredClaimNames.Jti);
    var expClaim = user.FindFirstValue(JwtRegisteredClaimNames.Exp);

    if (string.IsNullOrEmpty(jti) || string.IsNullOrEmpty(expClaim))
        return ServiceResult<bool>.Fail(ServiceErrorType.Validation, "Invalid token.");

    var expiresAt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)).UtcDateTime;
    await _revokedTokenRepository.AddAsync(jti, expiresAt);

    return ServiceResult<bool>.Success(true);
}
}