using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.Support.Api.Data;
using University.Support.Api.Models;

namespace University.Support.Api.Controllers;

public record AssignRequest(int AssetId, string AssignedToUpn, string? Note);
public record ReturnRequest(int AssignmentId, string? Note);

[ApiController]
[Route("api/assignments")]
public class AssignmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AssignmentsController(AppDbContext db) => _db = db;

    [HttpPost("assign")]
    public async Task<IActionResult> Assign([FromBody] AssignRequest req)
    {
        var asset = await _db.Assets.Include(a => a.Assignments).FirstOrDefaultAsync(a => a.Id == req.AssetId);
        if (asset == null) return NotFound("Asset bulunamadı.");

        var active = await _db.AssetAssignments.AnyAsync(x => x.AssetId == req.AssetId && x.ReturnedAt == null);
        if (active) return BadRequest("Bu cihaz zaten aktif zimmetli.");

        var assignment = new AssetAssignment
        {
            AssetId = req.AssetId,
            AssignedToUpn = req.AssignedToUpn,
            AssignedByUpn = "it.staff", // şimdilik sabit; AD ile gelecek
            AssignedAt = DateTime.UtcNow,
            Note = req.Note
        };

        asset.Status = "Assigned";

        _db.AssetAssignments.Add(assignment);
        await _db.SaveChangesAsync();

        return Ok(assignment);
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] ReturnRequest req)
    {
        var assignment = await _db.AssetAssignments.Include(x => x.Asset).FirstOrDefaultAsync(x => x.Id == req.AssignmentId);
        if (assignment == null) return NotFound("Zimmet kaydı bulunamadı.");
        if (assignment.ReturnedAt != null) return BadRequest("Bu zimmet zaten kapatılmış.");

        assignment.ReturnedAt = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(req.Note))
            assignment.Note = (assignment.Note ?? "") + "\n[RETURN] " + req.Note;

        if (assignment.Asset != null)
            assignment.Asset.Status = "InStock";

        await _db.SaveChangesAsync();
        return Ok(assignment);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var data = await _db.AssetAssignments
            .AsNoTracking()
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync();

        return Ok(data);
    }
}
