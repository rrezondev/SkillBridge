using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class StudentSkill
{
    public int StudentProfileId { get; set; }
    public int SkillId { get; set; }

    [MaxLength(40)]
    public string ProficiencyLevel { get; set; } = "Mesatar";

    public StudentProfile StudentProfile { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
