using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using University.Support.Api.Data;
using University.Support.Api.Models;
using University.Support.Api.Security;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAdRoleMapper _roleMapper;

    public AuthController(AppDbContext db, IAdRoleMapper roleMapper)
    {
        _db = db;
        _roleMapper = roleMapper;
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var upn = User.FindFirstValue(ClaimTypes.Upn)
                  ?? User.Identity?.Name
                  ?? "unknown";

        var role = _roleMapper.ResolveRole(User);

        var user = await _db.AppUsers.SingleOrDefaultAsync(x => x.Upn == upn);

        if (user == null)
        {
            user = new AppUser
            {
                Upn = upn,
                DisplayName = upn,
                Role = role
            };
            _db.AppUsers.Add(user);
        }
        else
        {
            user.Role = role;
            user.LastSeenAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        return Ok(user);
    }

    [HttpGet("login")]
    [Authorize]
    public async Task<IActionResult> Login()
    {
        // Login is handled by Windows authentication, just call Me to get user
        return await Me();
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // For Windows auth, logout is handled by browser/session
        // Frontend will clear localStorage
        return Ok(new { message = "Logged out successfully" });
    }
}
