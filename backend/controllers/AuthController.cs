using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinSer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _tokenService;
    private readonly ILogger<AuthController> _logger;
    
    public AuthController(
        IJwtTokenService tokenService,
        ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // TODO: Validate against your database
        // For demo purposes, hardcoded user
        if (request.Email == "admin@finser.com" && request.Password == "password123")
        {
            var user = new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@finser.com",
                Roles = new List<string> { "Admin", "User" },
                Permissions = new List<string> { "Products.Create", "Products.Edit" }
            };
            
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();
            
            // TODO: Save refresh token to database
            
            _logger.LogInformation("User {Username} logged in successfully", request.Email);
            
            return Ok(new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                User = user
            });
        }
        
        return Unauthorized(new { message = "Invalid credentials" });
    }
    
    [HttpPost("refresh")]
    [AllowAnonymous]
    public IActionResult Refresh([FromBody] RefreshTokenRequest request)
    {
        // Validate the expired access token
        ClaimsPrincipal? principal;
        try
        {
            principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        }
        catch
        {
            return Unauthorized(new { message = "Invalid access token" });
        }
        
        // TODO: Validate refresh token from database
        // For demo, just generate new tokens
        
        var userId = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = principal?.FindFirst(ClaimTypes.Name)?.Value;
        var email = principal?.FindFirst(ClaimTypes.Email)?.Value;
        var roles = principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        
        var user = new User
        {
            Id = int.Parse(userId!),
            Username = username!,
            Email = email!,
            Roles = roles!
        };
        
        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        
        // TODO: Update refresh token in database
        
        return Ok(new LoginResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        });
    }
    
    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        
        return Ok(new
        {
            userId,
            username,
            email,
            role
        });
    }
    
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        // TODO: Revoke refresh token in database
        
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        _logger.LogInformation("User {Username} logged out", username);
        
        return Ok(new { message = "Logged out successfully" });
    }
}
