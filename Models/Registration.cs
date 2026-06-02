using System.ComponentModel.DataAnnotations;

namespace EventManager.Models;

public class Registration
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid EventId { get; set; }

    public Event? Event { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(16)]
    [RegularExpression(@"^\+[1-9]\d{1,14}$", ErrorMessage = "Phone number must be in E.164 format (e.g. +12345678901).")]
    public string? PhoneNumber { get; set; }

    [MaxLength(254)]
    [EmailAddress]
    public string? Email { get; set; }
}
