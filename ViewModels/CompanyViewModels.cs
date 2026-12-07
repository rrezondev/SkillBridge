using System.ComponentModel.DataAnnotations;
using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class CompanyDashboardViewModel
{
    public CompanyProfile Company { get; set; } = null!;
    public int TotalInternships { get; set; }
    public int ActiveApprovedInternships { get; set; }
    public int PendingApprovalInternships { get; set; }
    public int TotalApplicants { get; set; }
    public int PendingApplications { get; set; }
    public List<InternshipApplication> RecentApplications { get; set; } = [];
    public List<Internship> Internships { get; set; } = [];
    public int TotalSentMessagesCount { get; set; }
    public int RepliedMessagesCount { get; set; }
    public int PendingMessagesCount { get; set; }
    public List<CompanySentMessageItemViewModel> RecentSentMessages { get; set; } = [];
}

public class CompanyProfileEditViewModel
{
    [Required(ErrorMessage = "Emri i kompanisë është i detyrueshëm.")]
    [MaxLength(150)]
    [Display(Name = "Emri i kompanisë")]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(2500)]
    [Display(Name = "Përshkrimi i kompanisë")]
    public string? Description { get; set; }

    [MaxLength(120)]
    [Display(Name = "Industria")]
    public string? Industry { get; set; }

    [MaxLength(80)]
    [Display(Name = "Qyteti")]
    public string? City { get; set; }

    [MaxLength(250)]
    [Url(ErrorMessage = "URL e pavlefshme (p.sh. https://kompania.com).")]
    [Display(Name = "Uebfaqja")]
    public string? Website { get; set; }

    [Required(ErrorMessage = "Email-i kontaktues është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Email i pavlefshëm.")]
    [MaxLength(150)]
    [Display(Name = "Email kontaktues")]
    public string ContactEmail { get; set; } = string.Empty;

    public string? CurrentLogoPath { get; set; }

    [Display(Name = "Logo e kompanisë (PNG, JPG, WEBP - maks. 2 MB)")]
    public IFormFile? LogoFile { get; set; }
}

public class CompanyApplicantsViewModel
{
    public int? InternshipId { get; set; }
    public ApplicationStatus? StatusFilter { get; set; }
    public List<Internship> CompanyInternships { get; set; } = [];
    public List<InternshipApplication> Applications { get; set; } = [];
}

public class CompanyApplicationDetailViewModel
{
    public InternshipApplication Application { get; set; } = null!;

    [Required]
    [Display(Name = "Statusi i aplikimit")]
    public ApplicationStatus NewStatus { get; set; }

    [MaxLength(1000)]
    [Display(Name = "Shënime të brendshme / Koment")]
    public string? CompanyNotes { get; set; }
}
