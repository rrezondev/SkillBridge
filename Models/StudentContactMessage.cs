using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class StudentContactMessage
{
    public int Id { get; set; }

    public int CompanyProfileId { get; set; }

    public int StudentProfileId { get; set; }

    [Required(ErrorMessage = "Titulli është i detyrueshëm.")]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesazhi është i detyrueshëm.")]
    [MaxLength(2500)]
    public string Message { get; set; } = string.Empty;

    public ContactMessageStatus Status { get; set; } = ContactMessageStatus.Pending;

    [MaxLength(2500)]
    public string? StudentReply { get; set; }

    public bool IsReadByStudent { get; set; } = false;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public CompanyProfile CompanyProfile { get; set; } = null!;

    public StudentProfile StudentProfile { get; set; } = null!;
}
