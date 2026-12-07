using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class CategorySummaryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IconClass { get; set; } = "bi-briefcase";
    public int ActiveInternshipCount { get; set; }
}

public class HomeViewModel
{
    public List<Internship> FeaturedInternships { get; set; } = [];
    public List<CategorySummaryViewModel> Categories { get; set; } = [];
    public int ActiveInternshipsCount { get; set; }
    public int CompaniesCount { get; set; }
    public int StudentsCount { get; set; }
    public int ApplicationsCount { get; set; }
}
