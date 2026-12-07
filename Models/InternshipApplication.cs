using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class InternshipApplication
{
    public int Id { get; set; }

    [Required]
    public int InternshipId { get; set; }

    [Required]
    public int StudentProfileId { get; set; }

    [Required(ErrorMessage = "Mesazhi motivues është i detyrueshëm.")]
    [MinLength(20, ErrorMessage = "Mesazhi motivues duhet të ketë së paku 20 karaktere.")]
    [MaxLength(2000)]
    public string MotivationMessage { get; set; } = string.Empty;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    [MaxLength(1000)]
    public string? CompanyNotes { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Internship Internship { get; set; } = null!;
    public StudentProfile StudentProfile { get; set; } = null!;
}
