using System.ComponentModel.DataAnnotations;
using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class InternshipFilterViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? City { get; set; }
    public WorkArrangement? WorkArrangement { get; set; }
    public int? MaxDurationMonths { get; set; }
    public string? DeadlineWindow { get; set; } // "7days", "14days", "30days", or null
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class InternshipListViewModel
{
    public InternshipFilterViewModel Filter { get; set; } = new();
    public List<Internship> Internships { get; set; } = [];
    public List<InternshipCategory> Categories { get; set; } = [];
    public IReadOnlyList<string> Cities { get; set; } = [];
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

public class ApplyInternshipViewModel
{
    public int InternshipId { get; set; }

    [Required(ErrorMessage = "Mesazhi motivues është i detyrueshëm.")]
    [MinLength(20, ErrorMessage = "Mesazhi motivues duhet të ketë së paku 20 karaktere.")]
    [MaxLength(2000, ErrorMessage = "Mesazhi motivues nuk mund të kalojë 2000 karaktere.")]
    [Display(Name = "Letër motivuese / Mesazh për kompaninë")]
    public string MotivationMessage { get; set; } = string.Empty;
}

public class InternshipDetailsViewModel
{
    public Internship Internship { get; set; } = null!;
    public List<Internship> RelatedInternships { get; set; } = [];
    public bool IsStudent { get; set; }
    public bool HasAlreadyApplied { get; set; }
    public InternshipApplication? ExistingApplication { get; set; }
    public bool StudentHasCv { get; set; }
    public ApplyInternshipViewModel ApplyForm { get; set; } = new();
}

public class InternshipFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titulli i praktikës është i detyrueshëm.")]
    [MaxLength(160)]
    [Display(Name = "Titulli i praktikës")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategoria është e detyrueshme.")]
    [Display(Name = "Kategoria / Fusha")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Qyteti është i detyrueshëm.")]
    [MaxLength(80)]
    [Display(Name = "Qyteti")]
    public string City { get; set; } = "Prishtinë";

    [Required]
    [Display(Name = "Mënyra e punës")]
    public WorkArrangement WorkArrangement { get; set; } = WorkArrangement.OnSite;

    [Required]
    [Range(1, 24, ErrorMessage = "Kohëzgjatja duhet të jetë ndërmjet 1 dhe 24 muaj.")]
    [Display(Name = "Kohëzgjatja (në muaj)")]
    public int DurationMonths { get; set; } = 3;

    [Display(Name = "Praktikë me pagesë")]
    public bool IsPaid { get; set; } = true;

    [Range(0, 10000, ErrorMessage = "Kompensimi duhet të jetë një vlerë valide në EUR.")]
    [Display(Name = "Kompensimi mujor (EUR)")]
    public decimal? MonthlyStipendEur { get; set; }

    [Range(1, 50, ErrorMessage = "Numri i pozitave duhet të jetë ndërmjet 1 dhe 50.")]
    [Display(Name = "Numri i pozitave të hapura")]
    public int OpenPositions { get; set; } = 1;

    [Required(ErrorMessage = "Afati i aplikimit është i detyrueshëm.")]
    [DataType(DataType.Date)]
    [Display(Name = "Afati i fundit për aplikim")]
    public DateTime ApplicationDeadline { get; set; } = DateTime.Today.AddMonths(1);

    [Required(ErrorMessage = "Përshkrimi është i detyrueshëm.")]
    [MaxLength(4000)]
    [Display(Name = "Përshkrimi i praktikës")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Përgjegjësitë janë të detyrueshme.")]
    [MaxLength(3000)]
    [Display(Name = "Përgjegjësitë kryesore")]
    public string Responsibilities { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kërkesat janë të detyrueshme.")]
    [MaxLength(3000)]
    [Display(Name = "Kërkesat dhe kualifikimet")]
    public string Requirements { get; set; } = string.Empty;

    [Display(Name = "Aftësitë e kërkuara")]
    public List<int> SelectedSkillIds { get; set; } = [];

    [MaxLength(300)]
    [Display(Name = "Shto aftësi të tjera (të ndara me presje)")]
    public string? AdditionalSkills { get; set; }

    [Display(Name = "Shpallja është aktive")]
    public bool IsActive { get; set; } = true;

    public List<InternshipCategory> AvailableCategories { get; set; } = [];
    public List<Skill> AvailableSkills { get; set; } = [];
}
