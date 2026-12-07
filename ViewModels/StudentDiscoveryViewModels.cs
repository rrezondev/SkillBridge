using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class StudentDiscoveryFilterViewModel
{
    public string? Search { get; set; }
    public string? City { get; set; }
    public string? University { get; set; }
    public string? StudyProgram { get; set; }
    public int? SkillId { get; set; }
    public InternshipAvailability? Availability { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class StudentSkillBadgeViewModel
{
    public string Name { get; set; } = string.Empty;
    public string ProficiencyLevel { get; set; } = string.Empty;
}

public class StudentCardViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string? ProfilePhotoPath { get; set; }
    public string University { get; set; } = string.Empty;
    public string StudyProgram { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ShortBio { get; set; } = string.Empty;
    public InternshipAvailability Availability { get; set; }
    public List<StudentSkillBadgeViewModel> Skills { get; set; } = [];
}

public class StudentDiscoveryListViewModel
{
    public StudentDiscoveryFilterViewModel Filter { get; set; } = new();
    public List<StudentCardViewModel> Students { get; set; } = [];
    public IReadOnlyList<string> Cities { get; set; } = [];
    public IReadOnlyList<string> Universities { get; set; } = [];
    public List<string> StudyPrograms { get; set; } = [];
    public List<Skill> Skills { get; set; } = [];
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class PublicStudentDetailViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string? ProfilePhotoPath { get; set; }
    public string University { get; set; } = string.Empty;
    public string StudyProgram { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string? Languages { get; set; }
    public InternshipAvailability Availability { get; set; }
    public List<StudentSkillBadgeViewModel> Skills { get; set; } = [];
    public bool CanDownloadCv { get; set; }
    public string? CvOriginalFileName { get; set; }
    public ContactStudentFormViewModel ContactForm { get; set; } = new();
    public bool OpenContactModal { get; set; }
}
