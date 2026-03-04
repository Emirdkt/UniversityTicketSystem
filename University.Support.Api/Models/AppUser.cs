using System;
using System.ComponentModel.DataAnnotations;

namespace University.Support.Api.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required(ErrorMessage = "UPN is required")]
    [MaxLength(256, ErrorMessage = "UPN cannot exceed 256 characters")]
    [EmailAddress(ErrorMessage = "UPN must be a valid email address")]
    public string Upn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Display name is required")]
    [MaxLength(256, ErrorMessage = "Display name cannot exceed 256 characters")]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(256, ErrorMessage = "Department cannot exceed 256 characters")]
    public string? Department { get; set; }

    [Required(ErrorMessage = "Role is required")]
    [MaxLength(50, ErrorMessage = "Role cannot exceed 50 characters")]
    [RegularExpression("^(Academic|Staff|Admin|Manager)$", ErrorMessage = "Invalid role. Valid values: Academic, Staff, Admin, Manager")]
    public string Role { get; set; } = "Academic";

    public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
}
