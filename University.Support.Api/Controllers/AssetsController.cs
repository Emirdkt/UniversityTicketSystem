using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.Support.Api.Data;
using University.Support.Api.Models;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AssetsController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Asset asset)
    {
        asset.Id = 0;
        asset.CreatedAt = DateTime.UtcNow;

        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();
        return Ok(asset);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var data = await _db.Assets
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var asset = await _db.Assets
            .Include(x => x.Assignments)
            .FirstOrDefaultAsync(x => x.Id == id);

        return asset == null ? NotFound() : Ok(asset);
    }
}
