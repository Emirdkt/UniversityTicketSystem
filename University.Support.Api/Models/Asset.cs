using System.ComponentModel.DataAnnotations;

namespace University.Support.Api.Models;

public class Asset
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string AssetTag { get; set; } = "";  // Üniversite etiket kodu (örn UNIVERSITY-PRN-001)

    [MaxLength(120)]
    public string Name { get; set; } = "";      // Cihaz adı (örn HP LaserJet)

    [MaxLength(60)]
    public string Type { get; set; } = "Other"; // Printer, PC, Monitor, AP...

    [MaxLength(80)]
    public string? Brand { get; set; }

    [MaxLength(80)]
    public string? Model { get; set; }

    [MaxLength(80)]
    public string SerialNo { get; set; } = "";  // Seri No (unique yapmak isteyeceğiz)

    [MaxLength(40)]
    public string Status { get; set; } = "InStock"; // InStock, Assigned, Repair, Retired

    [MaxLength(200)]
    public string? Location { get; set; } // Depo / bina / oda

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<AssetAssignment> Assignments { get; set; } = new();
}
