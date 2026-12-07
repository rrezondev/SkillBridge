using System.ComponentModel.DataAnnotations;
using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalInternships { get; set; }
    public int PendingInternshipsCount { get; set; }
    public int TotalApplications { get; set; }
    public List<AdminUserItemViewModel> RecentUsers { get; set; } = [];
    public List<Internship> PendingInternships { get; set; } = [];
    public List<Internship> LatestInternships { get; set; } = [];
    public List<InternshipApplication> RecentApplications { get; set; } = [];
}

public class AdminUserItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Detail { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminUsersViewModel
{
    public string? RoleFilter { get; set; }
    public string? Search { get; set; }
    public List<AdminUserItemViewModel> Users { get; set; } = [];
}

public class AdminInternshipsViewModel
{
    public ApprovalStatus? StatusFilter { get; set; }
    public bool OnlyExpired { get; set; }
    public string? Search { get; set; }
    public List<Internship> Internships { get; set; } = [];
}

public class AdminApplicationsViewModel
{
    public ApplicationStatus? StatusFilter { get; set; }
    public string? Search { get; set; }
    public List<InternshipApplication> Applications { get; set; } = [];
}

public class AdminCategoryViewModel
{
    public List<InternshipCategory> Categories { get; set; } = [];
    public AdminCategoryFormViewModel Form { get; set; } = new();
}

public class AdminCategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Emri i kategorisë është i detyrueshëm.")]
    [MaxLength(100)]
    [Display(Name = "Emri i kategorisë")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    [Display(Name = "Përshkrimi")]
    public string? Description { get; set; }

    [MaxLength(60)]
    [Display(Name = "Ikona (Bootstrap Icon class)")]
    public string IconClass { get; set; } = "bi-briefcase";

    [Display(Name = "Kategoria është aktive")]
    public bool IsActive { get; set; } = true;
}
