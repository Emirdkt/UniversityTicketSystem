using System.ComponentModel.DataAnnotations;

namespace University.Support.Api.Models;

public class AssetAssignment
{
    public int Id { get; set; }

    public int AssetId { get; set; }
    public Asset? Asset { get; set; }

    [MaxLength(256)]
    public string AssignedToUpn { get; set; } = "";  // AD’den gelecek (şimdilik string)

    [MaxLength(256)]
    public string AssignedByUpn { get; set; } = "";  // IT personeli (şimdilik string)

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public bool IsActive => ReturnedAt == null;
}
