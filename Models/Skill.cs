using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class Skill
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Emri i aftësisë është i detyrueshëm.")]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    public ICollection<StudentSkill> StudentSkills { get; set; } = new List<StudentSkill>();
    public ICollection<InternshipSkill> InternshipSkills { get; set; } = new List<InternshipSkill>();
}
