using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class InternshipCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Emri i kategorisë është i detyrueshëm.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [MaxLength(60)]
    public string IconClass { get; set; } = "bi-briefcase";

    public bool IsActive { get; set; } = true;

    public ICollection<Internship> Internships { get; set; } = new List<Internship>();
}
