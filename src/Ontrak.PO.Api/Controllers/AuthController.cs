using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserProfileRepository _userRepo;
    private readonly IConfiguration _config;

    public AuthController(IUserProfileRepository userRepo, IConfiguration config)
    {
        _userRepo = userRepo;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _userRepo.AsQueryable()
            .Include(u => u.AppRole)
            .FirstOrDefaultAsync(u => u.Username == request.Identifier || u.Email == request.Identifier);

        if (user == null)
            return Unauthorized(new { message = "Invalid username or password" });

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid username or password" });

        if (user.Status != "active")
            return Unauthorized(new { message = "Account is disabled" });

        user.LastLoginAt = DateTime.UtcNow;
        await _userRepo.UpdateAsync(user);

        var token = GenerateJwtToken(user);
        return Ok(new AuthResponse(
            token.Token, user.Username, user.Email, user.AppRole?.RoleCode ?? "USER", token.Expiration
        ));
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userRepo.AsQueryable().FirstOrDefaultAsync(u => u.Username == request.Username);
        if (existingUser != null)
            return Conflict(new { message = "Username already exists" });

        var existingEmail = await _userRepo.AsQueryable().FirstOrDefaultAsync(u => u.Email == request.Email);
        if (existingEmail != null)
            return Conflict(new { message = "Email already registered" });

        var user = new UserProfile
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            AppRoleId = request.AppRoleId,
            Status = "active"
        };

        await _userRepo.AddAsync(user);
        
        // Fetch it again to get the role info for token
        var userWithRole = await _userRepo.AsQueryable()
            .Include(u => u.AppRole)
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        var token = GenerateJwtToken(userWithRole!);
        return Ok(new AuthResponse(
            token.Token, user.Username, user.Email, userWithRole?.AppRole?.RoleCode ?? "USER", token.Expiration
        ));
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> GetProfile()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdStr == null || !int.TryParse(userIdStr, out var id))
            return Unauthorized();

        var user = await _userRepo.AsQueryable()
            .Include(u => u.AppRole)
            .FirstOrDefaultAsync(u => u.Id == id);
            
        if (user == null)
            return NotFound();

        AppRoleDto? roleDto = user.AppRole != null ? new AppRoleDto(user.AppRole.Id, user.AppRole.RoleCode, user.AppRole.RoleName, user.AppRole.Description, user.AppRole.Permissions) : null;

        return Ok(new UserProfileDto(
            user.Id, user.Username, user.Email, user.FullName,
            user.AppRoleId, user.Department?.DepartmentCode, user.Status, user.AvatarUrl, user.Phone, roleDto
        ));
    }

    private (string Token, DateTime Expiration) GenerateJwtToken(UserProfile user)
    {
        var secret = _config["Jwt:Secret"]!;
        var issuer = _config["Jwt:Issuer"]!;
        var audience = _config["Jwt:Audience"]!;
        var expirationMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "480");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.AppRole?.RoleCode ?? "USER")
        };

        var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiration);
    }
}
