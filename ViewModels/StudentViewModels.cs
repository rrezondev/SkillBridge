using System.ComponentModel.DataAnnotations;
using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class StudentDashboardViewModel
{
    public StudentProfile Profile { get; set; } = null!;
    public int ProfileCompletionPercentage { get; set; }
    public List<string> MissingProfileFields { get; set; } = [];
    public int TotalApplications { get; set; }
    public int SubmittedCount { get; set; }
    public int UnderReviewCount { get; set; }
    public int AcceptedCount { get; set; }
    public List<InternshipApplication> RecentApplications { get; set; } = [];
    public List<Internship> RecommendedInternships { get; set; } = [];
    public int TotalMessagesCount { get; set; }
    public int UnreadMessagesCount { get; set; }
    public int PendingMessagesCount { get; set; }
    public List<StudentInboxMessageItemViewModel> RecentMessages { get; set; } = [];
}

public class StudentProfileEditViewModel
{
    [Required(ErrorMessage = "Emri është i detyrueshëm.")]
    [MaxLength(100)]
    [Display(Name = "Emri")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mbiemri është i detyrueshëm.")]
    [MaxLength(100)]
    [Display(Name = "Mbiemri")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Email i pavlefshëm.")]
    [MaxLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    [Display(Name = "Numri i telefonit")]
    public string? PhoneNumber { get; set; }

    [MaxLength(80)]
    [Display(Name = "Qyteti")]
    public string? City { get; set; }

    [MaxLength(150)]
    [Display(Name = "Universiteti / Kolegji")]
    public string? University { get; set; }

    [MaxLength(150)]
    [Display(Name = "Programi studimor")]
    public string? StudyProgram { get; set; }

    [MaxLength(60)]
    [Display(Name = "Viti akademik")]
    public string? AcademicYear { get; set; }

    [MaxLength(1500)]
    [Display(Name = "Biografia e shkurtër")]
    public string? Bio { get; set; }

    [MaxLength(300)]
    [Display(Name = "Gjuhët e huaja (opsionale)")]
    public string? Languages { get; set; }

    [Display(Name = "Disponueshmëria për praktikë")]
    public InternshipAvailability Availability { get; set; } = InternshipAvailability.Immediately;

    [Display(Name = "Lejo kompanitë të shohin profilin tim")]
    public bool IsProfileVisibleToCompanies { get; set; }

    [Display(Name = "Lejo kompanitë të shkarkojnë CV-në time")]
    public bool AllowCompaniesToDownloadCv { get; set; }

    public int StudentProfileId { get; set; }
    public string? CurrentProfilePhotoPath { get; set; }
    public bool IsProfileEligibleForDiscovery { get; set; }
    public string? CurrentCvOriginalFileName { get; set; }
    public DateTime? CurrentCvUploadedAt { get; set; }
    public bool HasCv { get; set; }

    [Display(Name = "Foto e profilit (PNG, JPG, WEBP - maks. 2 MB)")]
    public IFormFile? ProfilePhotoFile { get; set; }

    [Display(Name = "Ngarko CV në formatin PDF (maks. 5 MB)")]
    public IFormFile? CvFile { get; set; }
}

public class StudentSkillsViewModel
{
    public List<StudentSkill> CurrentSkills { get; set; } = [];
    public List<Skill> SuggestedSkills { get; set; } = [];

    [Required(ErrorMessage = "Ju lutemi shkruani ose zgjidhni një aftësi.")]
    [MaxLength(80)]
    [Display(Name = "Aftësia")]
    public string SkillName { get; set; } = string.Empty;

    [MaxLength(40)]
    [Display(Name = "Niveli")]
    public string ProficiencyLevel { get; set; } = "Mesatar";
}
