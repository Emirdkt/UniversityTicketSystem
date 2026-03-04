using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using University.Support.Api.Data;
using University.Support.Api.Models;

namespace University.Support.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _cfg;

    public TicketsController(AppDbContext db, IConfiguration cfg)
    {
        _db = db;
        _cfg = cfg;
    }

    private string GetActor()
    {
        var actor = Request.Headers["X-User"].ToString();
        return string.IsNullOrWhiteSpace(actor) ? "localuser" : actor;
    }

    // =========================
    // AKADEMİSYEN: KENDİ TICKETLARIM
    // GET /api/tickets/mine
    // =========================
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var actor = GetActor();

        var mine = await _db.Tickets
            .Include(t => t.Messages)
            .Where(t => t.CreatedByUpn == actor)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(mine);
    }

    // =========================
    // STAFF/ADMIN: TÜM TICKETLAR
    // GET /api/tickets
    // =========================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _db.Tickets
            .Include(t => t.Messages)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(tickets);
    }

    // =========================
    // TEK TICKET
    // GET /api/tickets/{id}
    // =========================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null) return NotFound("Ticket bulunamadı.");
        return Ok(ticket);
    }

    // =========================
    // MESAJLAR: GET (405 FIX)
    // GET /api/tickets/{id}/messages
    // =========================
    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> GetMessages(int id)
    {
        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var msgs = ticket.Messages
            .OrderBy(m => m.CreatedAt)
            .ToList();

        return Ok(msgs);
    }

    // =========================
    // TICKET OLUŞTUR (AKADEMİSYEN)
    // POST /api/tickets
    // =========================
    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var actor = GetActor();

        // TicketNo: duplicate fix (ms + random suffix)
        var ticketNo = $"UNIV-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString("N")[..6]}";

        var ticket = new Ticket
        {
            TicketNo = ticketNo,
            Subject = dto.Subject?.Trim() ?? "",
            Category = dto.Category?.Trim() ?? "General",
            Priority = dto.Priority?.Trim() ?? "Normal",
            Location = dto.Location?.Trim(),
            RelatedSerialNo = dto.RelatedSerialNo?.Trim(),
            CreatedByUpn = actor,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        if (!string.IsNullOrWhiteSpace(dto.Message))
        {
            ticket.Messages.Add(new TicketMessage
            {
                AuthorUpn = actor,
                Body = dto.Message.Trim(),
                IsInternal = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        // ✅ Otomatik atama (StaffPool) - kullanıcıya seçtirmiyoruz
        var pool = _cfg.GetSection("Assignment:StaffPool").Get<string[]>() ?? Array.Empty<string>();
        if (pool.Length > 0)
        {
            var openCounts = await _db.Tickets
                .Where(t => t.AssignedToUpn != null && t.Status != "Closed")
                .GroupBy(t => t.AssignedToUpn!)
                .Select(g => new { Upn = g.Key, Cnt = g.Count() })
                .ToListAsync();

            string pick = pool[0];
            int best = int.MaxValue;

            foreach (var upn in pool)
            {
                var cnt = openCounts.FirstOrDefault(x => x.Upn == upn)?.Cnt ?? 0;
                if (cnt < best)
                {
                    best = cnt;
                    pick = upn;
                }
            }

            ticket.AssignedToUpn = pick;
            ticket.Status = "InProgress";
        }

        _db.Tickets.Add(ticket);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            // Nadir de olsa duplicate olursa retry gibi davranalım
            return StatusCode(500, "Ticket kaydedilemedi: " + ex.Message);
        }

        return Ok(ticket);
    }

    // =========================
    // STAFF: TICKET ATA
    // POST /api/tickets/assign
    // =========================
    [HttpPost("assign")]
    public async Task<IActionResult> Assign([FromBody] AssignTicketRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == req.TicketId);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var actor = GetActor();

        ticket.AssignedToUpn = req.AssignedToUpn?.Trim();
        ticket.Status = "InProgress";

        ticket.Messages.Add(new TicketMessage
        {
            AuthorUpn = actor,
            Body = $"Ticket {ticket.AssignedToUpn} kullanıcısına atandı.",
            IsInternal = true,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(ticket);
    }

    // =========================
    // STAFF: TICKET KAPAT
    // POST /api/tickets/close
    // =========================
    [HttpPost("close")]
    public async Task<IActionResult> Close([FromBody] CloseTicketRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == req.TicketId);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var actor = GetActor();

        ticket.Status = "Closed";

        ticket.Messages.Add(new TicketMessage
        {
            AuthorUpn = actor,
            Body = string.IsNullOrWhiteSpace(req.Note) ? "Ticket kapatıldı." : $"Ticket kapatıldı. Not: {req.Note}",
            IsInternal = true,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(ticket);
    }

    // =========================
    // MESAJ EKLE (Akademisyen/Staff)
    // POST /api/tickets/{id}/messages
    // =========================
    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> AddMessage(int id, [FromBody] AddTicketMessageDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var actor = GetActor();

        if (string.IsNullOrWhiteSpace(dto.Body))
            return BadRequest("Body boş olamaz.");

        ticket.Messages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            AuthorUpn = actor,
            Body = dto.Body.Trim(),
            IsInternal = dto.IsInternal, // akademisyen false gönderecek
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }

    // =========================
    // TICKET GÜNCELLE (Staff/Admin/Manager)
    // PUT /api/tickets/{id}
    // =========================
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(int id, [FromBody] UpdateTicketDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var role = Request.Headers["X-Role"].ToString();
        if (string.IsNullOrWhiteSpace(role) || (role != "Admin" && role != "Staff" && role != "Manager"))
            return Forbid("Bu işlem için yetkiniz yok.");

        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var actor = GetActor();

        // Update fields
        if (!string.IsNullOrWhiteSpace(dto.Subject))
            ticket.Subject = dto.Subject.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Category))
            ticket.Category = dto.Category.Trim();

        if (!string.IsNullOrWhiteSpace(dto.Priority))
            ticket.Priority = dto.Priority.Trim();

        if (dto.Location != null)
            ticket.Location = dto.Location.Trim();

        if (dto.RelatedSerialNo != null)
            ticket.RelatedSerialNo = dto.RelatedSerialNo.Trim();

        // Add internal note if provided
        if (!string.IsNullOrWhiteSpace(dto.Note))
        {
            ticket.Messages.Add(new TicketMessage
            {
                AuthorUpn = actor,
                Body = $"Ticket güncellendi. Not: {dto.Note.Trim()}",
                IsInternal = true,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
        return Ok(ticket);
    }

    // =========================
    // TICKET YENİDEN ATA (Staff/Admin/Manager)
    // POST /api/tickets/reassign
    // =========================
    [HttpPost("reassign")]
    public async Task<IActionResult> Reassign([FromBody] ReassignTicketRequest req)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var role = Request.Headers["X-Role"].ToString();
        if (string.IsNullOrWhiteSpace(role) || (role != "Admin" && role != "Staff" && role != "Manager"))
            return Forbid("Bu işlem için yetkiniz yok.");

        var ticket = await _db.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == req.TicketId);

        if (ticket == null) return NotFound("Ticket bulunamadı.");

        var actor = GetActor();

        var oldAssignee = ticket.AssignedToUpn;
        ticket.AssignedToUpn = req.AssignedToUpn?.Trim();
        ticket.Status = "InProgress";

        ticket.Messages.Add(new TicketMessage
        {
            AuthorUpn = actor,
            Body = $"Ticket yeniden atandı: {oldAssignee} -> {ticket.AssignedToUpn}",
            IsInternal = true,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return Ok(ticket);
    }

    // =========================
    // STAFF: KULLANICI ADINA TICKET OLUŞTUR
    // POST /api/tickets/for-user
    // =========================
    [HttpPost("for-user")]
    public async Task<IActionResult> CreateTicketForUser([FromBody] CreateTicketForUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var role = Request.Headers["X-Role"].ToString();
        if (string.IsNullOrWhiteSpace(role) || (role != "Admin" && role != "Staff"))
            return Forbid("Bu işlem için yetkiniz yok.");

        if (string.IsNullOrWhiteSpace(dto.CreatedByUpn))
            return BadRequest("CreatedByUpn gerekli.");

        var actor = GetActor();

        // TicketNo: duplicate fix (ms + random suffix)
        var ticketNo = $"UNIV-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString("N")[..6]}";

        var ticket = new Ticket
        {
            TicketNo = ticketNo,
            Subject = dto.Subject?.Trim() ?? "",
            Category = "General",
            Priority = "Normal",
            Location = dto.Location?.Trim(),
            RelatedSerialNo = dto.RelatedSerialNo?.Trim(),
            CreatedByUpn = dto.CreatedByUpn.Trim(),
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        if (!string.IsNullOrWhiteSpace(dto.Message))
        {
            ticket.Messages.Add(new TicketMessage
            {
                AuthorUpn = actor,
                Body = dto.Message.Trim(),
                IsInternal = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        // Opsiyonel atama
        if (!string.IsNullOrWhiteSpace(dto.AssignedToUpn))
        {
            ticket.AssignedToUpn = dto.AssignedToUpn.Trim();
            ticket.Status = "InProgress";
        }
        else
        {
            // Otomatik atama (StaffPool)
            var pool = _cfg.GetSection("Assignment:StaffPool").Get<string[]>() ?? Array.Empty<string>();
            if (pool.Length > 0)
            {
                var openCounts = await _db.Tickets
                    .Where(t => t.AssignedToUpn != null && t.Status != "Closed")
                    .GroupBy(t => t.AssignedToUpn!)
                    .Select(g => new { Upn = g.Key, Cnt = g.Count() })
                    .ToListAsync();

                string pick = pool[0];
                int best = int.MaxValue;

                foreach (var upn in pool)
                {
                    var cnt = openCounts.FirstOrDefault(x => x.Upn == upn)?.Cnt ?? 0;
                    if (cnt < best)
                    {
                        best = cnt;
                        pick = upn;
                    }
                }

                ticket.AssignedToUpn = pick;
                ticket.Status = "InProgress";
            }
        }

        _db.Tickets.Add(ticket);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return StatusCode(500, "Ticket kaydedilemedi: " + ex.Message);
        }

        return Ok(ticket);
    }

    // =========================
    // TICKET SİL (Staff/Admin/Manager)
    // DELETE /api/tickets/{id}
    // =========================
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var role = Request.Headers["X-Role"].ToString();
        if (string.IsNullOrWhiteSpace(role) || (role != "Admin" && role != "Staff" && role != "Manager"))
            return Forbid("Bu işlem için yetkiniz yok.");

        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket == null) return NotFound("Ticket bulunamadı.");

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }
}

/* =========================
   DTOs
========================= */

public class CreateTicketDto
{
    [Required(ErrorMessage = "Subject is required")]
    [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    [RegularExpression("^(General|Hardware|Software|Network|Access|Other)$", ErrorMessage = "Invalid category. Valid values: General, Hardware, Software, Network, Access, Other")]
    public string Category { get; set; } = "General";

    [Required(ErrorMessage = "Priority is required")]
    [RegularExpression("^(Low|Normal|High|Urgent)$", ErrorMessage = "Invalid priority. Valid values: Low, Normal, High, Urgent")]
    public string Priority { get; set; } = "Normal";

    [MaxLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string? Location { get; set; }

    [MaxLength(80, ErrorMessage = "RelatedSerialNo cannot exceed 80 characters")]
    public string? RelatedSerialNo { get; set; }

    [MaxLength(4000, ErrorMessage = "Message cannot exceed 4000 characters")]
    public string? Message { get; set; }
}

public class AssignTicketRequest
{
    [Required(ErrorMessage = "TicketId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TicketId must be a positive integer")]
    public int TicketId { get; set; }

    [Required(ErrorMessage = "AssignedToUpn is required")]
    [EmailAddress(ErrorMessage = "AssignedToUpn must be a valid email address")]
    [MaxLength(256, ErrorMessage = "AssignedToUpn cannot exceed 256 characters")]
    public string AssignedToUpn { get; set; } = string.Empty;
}

public class CloseTicketRequest
{
    [Required(ErrorMessage = "TicketId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TicketId must be a positive integer")]
    public int TicketId { get; set; }

    [MaxLength(1000, ErrorMessage = "Note cannot exceed 1000 characters")]
    public string? Note { get; set; }
}

public class AddTicketMessageDto
{
    [Required(ErrorMessage = "Body is required")]
    [MaxLength(4000, ErrorMessage = "Body cannot exceed 4000 characters")]
    public string? Body { get; set; }
    public bool IsInternal { get; set; } = true;
}

public class UpdateTicketDto
{
    [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    public string? Subject { get; set; }

    [RegularExpression("^(General|Hardware|Software|Network|Access|Other)$", ErrorMessage = "Invalid category. Valid values: General, Hardware, Software, Network, Access, Other")]
    public string? Category { get; set; }

    [RegularExpression("^(Low|Normal|High|Urgent)$", ErrorMessage = "Invalid priority. Valid values: Low, Normal, High, Urgent")]
    public string? Priority { get; set; }

    [MaxLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string? Location { get; set; }

    [MaxLength(80, ErrorMessage = "RelatedSerialNo cannot exceed 80 characters")]
    public string? RelatedSerialNo { get; set; }

    [MaxLength(1000, ErrorMessage = "Note cannot exceed 1000 characters")]
    public string? Note { get; set; }
}

public class ReassignTicketRequest
{
    [Required(ErrorMessage = "TicketId is required")]
    [Range(1, int.MaxValue, ErrorMessage = "TicketId must be a positive integer")]
    public int TicketId { get; set; }

    [Required(ErrorMessage = "AssignedToUpn is required")]
    [EmailAddress(ErrorMessage = "AssignedToUpn must be a valid email address")]
    [MaxLength(256, ErrorMessage = "AssignedToUpn cannot exceed 256 characters")]
    public string AssignedToUpn { get; set; } = string.Empty;
}

public class CreateTicketForUserDto
{
    [Required(ErrorMessage = "CreatedByUpn is required")]
    [EmailAddress(ErrorMessage = "CreatedByUpn must be a valid email address")]
    [MaxLength(256, ErrorMessage = "CreatedByUpn cannot exceed 256 characters")]
    public string? CreatedByUpn { get; set; } // Akademisyen UPN

    [EmailAddress(ErrorMessage = "AssignedToUpn must be a valid email address")]
    [MaxLength(256, ErrorMessage = "AssignedToUpn cannot exceed 256 characters")]
    public string? AssignedToUpn { get; set; } // Opsiyonel staff ataması

    [Required(ErrorMessage = "Subject is required")]
    [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    public string Subject { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
    public string? Location { get; set; }

    [MaxLength(80, ErrorMessage = "RelatedSerialNo cannot exceed 80 characters")]
    public string? RelatedSerialNo { get; set; }

    [MaxLength(4000, ErrorMessage = "Message cannot exceed 4000 characters")]
    public string? Message { get; set; }
}
