using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillBridge.Models;

public class Internship
{
    public int Id { get; set; }

    [Required]
    public int CompanyProfileId { get; set; }

    [Required(ErrorMessage = "Kategoria është e detyrueshme.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Titulli i praktikës është i detyrueshëm.")]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Përshkrimi është i detyrueshëm.")]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Përgjegjësitë janë të detyrueshme.")]
    [MaxLength(3000)]
    public string Responsibilities { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kërkesat janë të detyrueshme.")]
    [MaxLength(3000)]
    public string Requirements { get; set; } = string.Empty;

    [Required(ErrorMessage = "Qyteti është i detyrueshëm.")]
    [MaxLength(80)]
    public string City { get; set; } = string.Empty;

    [Required]
    public WorkArrangement WorkArrangement { get; set; } = WorkArrangement.OnSite;

    [Range(1, 24, ErrorMessage = "Kohëzgjatja duhet të jetë ndërmjet 1 dhe 24 muaj.")]
    public int DurationMonths { get; set; } = 3;

    public bool IsPaid { get; set; } = true;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 10000, ErrorMessage = "Kompensimi duhet të jetë një vlerë valide në EUR.")]
    public decimal? MonthlyStipendEur { get; set; }

    [Range(1, 50, ErrorMessage = "Numri i pozitave duhet të jetë së paku 1.")]
    public int OpenPositions { get; set; } = 1;

    [Required(ErrorMessage = "Afati i aplikimit është i detyrueshëm.")]
    [DataType(DataType.Date)]
    public DateTime ApplicationDeadline { get; set; }

    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;

    [MaxLength(500)]
    public string? AdminNote { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public CompanyProfile CompanyProfile { get; set; } = null!;
    public InternshipCategory Category { get; set; } = null!;
    public ICollection<InternshipSkill> InternshipSkills { get; set; } = new List<InternshipSkill>();
    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();

    [NotMapped]
    public bool IsExpired => ApplicationDeadline.Date < DateTime.UtcNow.Date;
}
