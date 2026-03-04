using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using University.Support.Api.Data;
using University.Support.Api.Models;
using University.Support.Api.Security;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/users")]
// [Authorize] // Temporarily commented out for testing
public class UsersController : ControllerBase
{
    // Test endpoint without authentication for development
    [HttpGet("test")]
    [AllowAnonymous]
    public IActionResult Test()
    {
        return Ok(new { message = "Users API is working", timestamp = DateTime.UtcNow });
    }

    private readonly AppDbContext _db;
    private readonly IAdRoleMapper _roleMapper;

    public UsersController(AppDbContext db, IAdRoleMapper roleMapper)
    {
        _db = db;
        _roleMapper = roleMapper;
    }

    [HttpGet]
    [AllowAnonymous] // Temporary for testing
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] string? department,
        [FromQuery] string? role,
        [FromQuery] bool? activeOnly = true)
    {
        var query = _db.AppUsers.AsQueryable();

        if (activeOnly == true)
        {
            // Consider users active if they've been seen in the last 30 days
            var cutoff = DateTime.UtcNow.AddDays(-30);
            query = query.Where(u => u.LastSeenAt >= cutoff);
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(u =>
                u.Upn.Contains(search) ||
                u.DisplayName.Contains(search) ||
                (u.Department != null && u.Department.Contains(search)));
        }

        if (!string.IsNullOrEmpty(department))
        {
            query = query.Where(u => u.Department == department);
        }

        if (!string.IsNullOrEmpty(role))
        {
            query = query.Where(u => u.Role == role);
        }

        var users = await query
            .OrderByDescending(u => u.LastSeenAt)
            .Select(u => new
            {
                u.Id,
                u.Upn,
                u.DisplayName,
                u.Department,
                u.Role,
                u.LastSeenAt,
                IsActive = u.LastSeenAt >= DateTime.UtcNow.AddDays(-30)
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null)
            return NotFound();

        // Get user activity (recent tickets and messages)
        var recentTickets = await _db.Tickets
            .Where(t => t.CreatedByUpn == user.Upn || t.AssignedToUpn == user.Upn)
            .OrderByDescending(t => t.CreatedAt)
            .Take(10)
            .Select(t => new
            {
                t.Id,
                t.TicketNo,
                t.Subject,
                t.Status,
                t.CreatedAt,
                Role = t.CreatedByUpn == user.Upn ? "Creator" : "Assignee"
            })
            .ToListAsync();

        var activity = await _db.TicketMessages
            .Where(m => m.AuthorUpn == user.Upn)
            .OrderByDescending(m => m.CreatedAt)
            .Take(20)
            .Select(m => new
            {
                m.Id,
                m.TicketId,
                m.Body,
                m.IsInternal,
                m.CreatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            user.Id,
            user.Upn,
            user.DisplayName,
            user.Department,
            user.Role,
            user.LastSeenAt,
            IsActive = user.LastSeenAt >= DateTime.UtcNow.AddDays(-30),
            RecentTickets = recentTickets,
            RecentActivity = activity
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _db.AppUsers.FindAsync(id);
        if (user == null)
            return NotFound();

        // Only allow certain roles to be updated
        var allowedRoles = new[] { AppRoles.Academic, AppRoles.Staff, AppRoles.Admin, AppRoles.Manager };
        if (!allowedRoles.Contains(request.Role))
            return BadRequest("Invalid role");

        user.DisplayName = request.DisplayName ?? user.DisplayName;
        user.Department = request.Department;
        user.Role = request.Role ?? user.Role;

        await _db.SaveChangesAsync();

        return Ok(user);
    }

    [HttpPost("{id}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null)
            return NotFound();

        // In a real implementation, this would trigger a password reset email
        // For now, we'll just return success
        // This would typically integrate with AD or identity provider

        return Ok(new { message = "Password reset initiated" });
    }

    [HttpPost("{id}/toggle-status")]
    public async Task<IActionResult> ToggleUserStatus(int id)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null)
            return NotFound();

        // For deactivation, set LastSeenAt to a very old date
        // For reactivation, set it to now
        var isCurrentlyActive = user.LastSeenAt >= DateTime.UtcNow.AddDays(-30);

        if (isCurrentlyActive)
        {
            // Deactivate by setting old date
            user.LastSeenAt = DateTime.UtcNow.AddYears(-1);
        }
        else
        {
            // Reactivate by setting current date
            user.LastSeenAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            user.Id,
            IsActive = !isCurrentlyActive,
            user.LastSeenAt
        });
    }

    [HttpGet("{id}/activity")]
    public async Task<IActionResult> GetUserActivity(int id, [FromQuery] int limit = 50)
    {
        var user = await _db.AppUsers.FindAsync(id);
        if (user == null)
            return NotFound();

        // Get comprehensive activity log
        var ticketActivity = await _db.Tickets
            .Where(t => t.CreatedByUpn == user.Upn || t.AssignedToUpn == user.Upn)
            .OrderByDescending(t => t.CreatedAt)
            .Take(limit)
            .Select(t => new
            {
                Type = "Ticket",
                Action = t.CreatedByUpn == user.Upn ? "Created" : "Assigned",
                TicketId = t.Id,
                TicketNo = t.TicketNo,
                Subject = t.Subject,
                Body = "",
                Timestamp = t.CreatedAt
            })
            .ToListAsync();

        var messageActivity = await _db.TicketMessages
            .Where(m => m.AuthorUpn == user.Upn)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .Select(m => new
            {
                Type = "Message",
                Action = m.IsInternal ? "Internal Note" : "Message",
                TicketId = m.TicketId,
                TicketNo = "",
                Subject = "",
                Body = m.Body.Length > 100 ? m.Body.Substring(0, 100) + "..." : m.Body,
                Timestamp = m.CreatedAt
            })
            .ToListAsync();

        var allActivity = ticketActivity.Concat(messageActivity)
            .OrderByDescending(a => a.Timestamp)
            .Take(limit)
            .ToList();

        return Ok(allActivity);
    }
}

public class UpdateUserRequest
{
    [MaxLength(200, ErrorMessage = "DisplayName cannot exceed 200 characters")]
    public string? DisplayName { get; set; }

    [MaxLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string? Department { get; set; }

    [RegularExpression("^(Academic|Staff|Admin|Manager)$", ErrorMessage = "Invalid role. Valid values: Academic, Staff, Admin, Manager")]
    public string? Role { get; set; }
}
