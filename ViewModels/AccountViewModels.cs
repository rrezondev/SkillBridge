using System.ComponentModel.DataAnnotations;

namespace SkillBridge.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email-i është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [DataType(DataType.Password)]
    [Display(Name = "Fjalëkalimi")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Më mbaj mend")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterStudentViewModel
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
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Qyteti është i detyrueshëm.")]
    [Display(Name = "Qyteti")]
    public string City { get; set; } = "Prishtinë";

    [Required(ErrorMessage = "Universiteti është i detyrueshëm.")]
    [Display(Name = "Universiteti")]
    public string University { get; set; } = string.Empty;

    [Required(ErrorMessage = "Programi studimor është i detyrueshëm.")]
    [MaxLength(150)]
    [Display(Name = "Programi studimor")]
    public string StudyProgram { get; set; } = string.Empty;

    [Required(ErrorMessage = "Viti akademik është i detyrueshëm.")]
    [Display(Name = "Viti akademik")]
    public string AcademicYear { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 8 karaktere.")]
    [DataType(DataType.Password)]
    [Display(Name = "Fjalëkalimi")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Fjalëkalimet nuk përputhen.")]
    [Display(Name = "Konfirmo fjalëkalimin")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class RegisterCompanyViewModel
{
    [Required(ErrorMessage = "Emri i kompanisë është i detyrueshëm.")]
    [MaxLength(150)]
    [Display(Name = "Emri i kompanisë")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Emri i personit kontaktues është i detyrueshëm.")]
    [MaxLength(100)]
    [Display(Name = "Emri i përfaqësuesit")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mbiemri i personit kontaktues është i detyrueshëm.")]
    [MaxLength(100)]
    [Display(Name = "Mbiemri i përfaqësuesit")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email-i i llogarisë është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [Display(Name = "Email i llogarisë")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email-i kontaktues i kompanisë është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Ju lutemi shkruani një email të vlefshëm.")]
    [Display(Name = "Email publik kontaktues")]
    public string ContactEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Qyteti është i detyrueshëm.")]
    [Display(Name = "Qyteti")]
    public string City { get; set; } = "Prishtinë";

    [Required(ErrorMessage = "Industria është e detyrueshme.")]
    [Display(Name = "Industria")]
    public string Industry { get; set; } = string.Empty;

    [Url(ErrorMessage = "Ju lutemi shkruani një URL të vlefshme (p.sh. https://kompania.com).")]
    [Display(Name = "Uebfaqja (opsionale)")]
    public string? Website { get; set; }

    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Fjalëkalimi duhet të ketë së paku 8 karaktere.")]
    [DataType(DataType.Password)]
    [Display(Name = "Fjalëkalimi")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Fjalëkalimet nuk përputhen.")]
    [Display(Name = "Konfirmo fjalëkalimin")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
