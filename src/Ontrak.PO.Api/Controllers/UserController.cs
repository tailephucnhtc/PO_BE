using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ontrak.PO.Application.DTOs;
using Ontrak.PO.Application.Interfaces;
using Ontrak.PO.Domain.Entities;

namespace Ontrak.PO.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserProfileRepository _userRepo;
    private readonly IAppRoleRepository _roleRepo;

    public UserController(IUserProfileRepository userRepo, IAppRoleRepository roleRepo)
    {
        _userRepo = userRepo;
        _roleRepo = roleRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetUsers()
    {
        var users = await _userRepo.AsQueryable()
            .Include(u => u.AppRole)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return Ok(users.Select(u => new UserProfileDto(
            u.Id, u.Username, u.Email, u.FullName,
            u.AppRoleId, u.Department?.DepartmentCode, u.Status, u.AvatarUrl, u.Phone,
            u.AppRole != null ? new AppRoleDto(u.AppRole.Id, u.AppRole.RoleCode, u.AppRole.RoleName, u.AppRole.Description, u.AppRole.Permissions) : null
        )));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserProfileDto>> GetUser(int id)
    {
        var user = await _userRepo.AsQueryable()
            .Include(u => u.AppRole)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        return Ok(new UserProfileDto(
            user.Id, user.Username, user.Email, user.FullName,
            user.AppRoleId, user.Department?.DepartmentCode, user.Status, user.AvatarUrl, user.Phone,
            user.AppRole != null ? new AppRoleDto(user.AppRole.Id, user.AppRole.RoleCode, user.AppRole.RoleName, user.AppRole.Description, user.AppRole.Permissions) : null
        ));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UserProfileDto request)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound();

        user.FullName = request.FullName;
        user.AppRoleId = request.AppRoleId;
        user.Status = request.Status;
        user.AvatarUrl = request.AvatarUrl;
        user.Phone = request.Phone;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepo.UpdateAsync(user);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound();

        await _userRepo.DeleteAsync(user);
        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult> GetUserStats()
    {
        var users = await _userRepo.AsQueryable().ToListAsync();
        
        return Ok(new
        {
            total = users.Count,
            active = users.Count(u => u.Status == "active"),
            inactive = users.Count(u => u.Status == "inactive"),
            suspended = users.Count(u => u.Status == "suspended")
        });
    }

    [HttpGet("roles")]
    public async Task<ActionResult<IEnumerable<AppRoleDto>>> GetRoles()
    {
        var roles = await _roleRepo.AsQueryable().ToListAsync();
        return Ok(roles.Select(r => new AppRoleDto(r.Id, r.RoleCode, r.RoleName, r.Description, r.Permissions)));
    }

    [HttpPost("roles")]
    public async Task<ActionResult<AppRoleDto>> CreateRole([FromBody] AppRoleDto request)
    {
        var roleCode = request.RoleCode?.Trim().ToUpperInvariant();
        var roleName = request.RoleName?.Trim();

        if (string.IsNullOrWhiteSpace(roleCode))
        {
            return BadRequest("Role code is required.");
        }

        if (string.IsNullOrWhiteSpace(roleName))
        {
            return BadRequest("Role name is required.");
        }

        var exists = await _roleRepo.AsQueryable().AnyAsync(r => r.RoleCode == roleCode);
        if (exists)
        {
            return Conflict($"Role code '{roleCode}' already exists.");
        }

        var role = new AppRole
        {
            RoleCode = roleCode,
            RoleName = roleName,
            Description = request.Description,
            Permissions = request.Permissions,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _roleRepo.AddAsync(role);

        var dto = new AppRoleDto(role.Id, role.RoleCode, role.RoleName, role.Description, role.Permissions);
        return CreatedAtAction(nameof(GetRoles), dto);
    }

    [HttpPut("roles/{id}")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] AppRoleDto request)
    {
        var role = await _roleRepo.GetByIdAsync(id);
        if (role == null) return NotFound();

        role.RoleName = request.RoleName;
        role.Description = request.Description;
        role.Permissions = request.Permissions;
        role.UpdatedAt = DateTime.UtcNow;

        await _roleRepo.UpdateAsync(role);
        
        // Synchronize permissions to users with this role
        var users = await _userRepo.AsQueryable().Where(u => u.AppRoleId == id).ToListAsync();
        foreach (var user in users)
        {
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);
        }

        return NoContent();
    }

    [HttpPost("{id}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] string newPassword)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound();

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepo.UpdateAsync(user);
        return Ok(new { message = "Password updated successfully" });
    }
}
