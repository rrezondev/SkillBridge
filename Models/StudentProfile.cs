using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public class StudentProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Emri është i detyrueshëm.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mbiemri është i detyrueshëm.")]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    [MaxLength(150)]
    public string? University { get; set; }

    [MaxLength(150)]
    public string? StudyProgram { get; set; }

    [MaxLength(60)]
    public string? AcademicYear { get; set; }

    [MaxLength(1500)]
    public string? Bio { get; set; }

    [MaxLength(300)]
    public string? ProfilePhotoPath { get; set; }

    [MaxLength(300)]
    public string? Languages { get; set; }

    public InternshipAvailability Availability { get; set; } = InternshipAvailability.Immediately;

    public bool IsProfileVisibleToCompanies { get; set; } = false;

    public bool AllowCompaniesToDownloadCv { get; set; } = false;

    [MaxLength(260)]
    public string? CvFileName { get; set; }

    [MaxLength(260)]
    public string? CvOriginalFileName { get; set; }

    public DateTime? CvUploadedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<StudentSkill> StudentSkills { get; set; } = new List<StudentSkill>();
    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();
    public ICollection<StudentContactMessage> ReceivedContactMessages { get; set; } = new List<StudentContactMessage>();
}
