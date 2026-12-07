using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class CompanyProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Emri i kompanisë është i detyrueshëm.")]
    [MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(2500)]
    public string? Description { get; set; }

    [MaxLength(120)]
    public string? Industry { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    [MaxLength(250)]
    [Url(ErrorMessage = "Ju lutemi shkruani një URL të vlefshme (p.sh. https://kompania.com).")]
    public string? Website { get; set; }

    [Required(ErrorMessage = "Email-i kontaktues është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [MaxLength(150)]
    public string ContactEmail { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? LogoPath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Internship> Internships { get; set; } = new List<Internship>();
    public ICollection<StudentContactMessage> SentContactMessages { get; set; } = new List<StudentContactMessage>();
}
