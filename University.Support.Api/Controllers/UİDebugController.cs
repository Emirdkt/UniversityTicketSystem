using Microsoft.AspNetCore.Mvc;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/debug")]
public class UiDebugController : ControllerBase
{
    [HttpGet("uifiles")]
    public IActionResult UiFiles()
    {
        var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uiRoot = Path.Combine(webRoot, "ui");

        if (!Directory.Exists(uiRoot))
            return Ok(new { exists = false, uiRoot });

        var files = Directory.GetFiles(uiRoot, "*.*", SearchOption.TopDirectoryOnly)
                             .Select(Path.GetFileName)
                             .OrderBy(x => x)
                             .ToList();

        return Ok(new { exists = true, uiRoot, files });
    }
}
