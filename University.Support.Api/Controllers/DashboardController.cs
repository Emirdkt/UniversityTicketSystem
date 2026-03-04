using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.Support.Api.Data;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet("staff")]
    public async Task<IActionResult> StaffSummary()
    {
        var totalUsers = await _db.AppUsers.CountAsync();
        var totalTickets = await _db.Tickets.CountAsync();
        var openTickets = await _db.Tickets.CountAsync(t => t.Status != "Closed");

        var totalAssets = await _db.Assets.CountAsync();
        var activeAssignments = await _db.AssetAssignments
            .CountAsync(a => a.ReturnedAt == null);

        return Ok(new
        {
            totalUsers,
            totalTickets,
            openTickets,
            totalAssets,
            activeAssignments
        });
    }
}
