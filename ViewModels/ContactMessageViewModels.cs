using System.ComponentModel.DataAnnotations;
using SkillBridge.Models;

namespace SkillBridge.ViewModels;

public class ContactStudentFormViewModel
{
    public int StudentProfileId { get; set; }

    [Required(ErrorMessage = "Titulli është i detyrueshëm.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Titulli duhet të ketë nga 3 deri në 200 karaktere.")]
    [Display(Name = "Titulli")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mesazhi është i detyrueshëm.")]
    [StringLength(2500, MinimumLength = 10, ErrorMessage = "Mesazhi duhet të ketë së paku 10 karaktere.")]
    [Display(Name = "Mesazhi")]
    public string Message { get; set; } = string.Empty;
}

public class StudentInboxMessageItemViewModel
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoPath { get; set; }
    public string? CompanyCity { get; set; }
    public string? CompanyIndustry { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string MessagePreview { get; set; } = string.Empty;
    public ContactMessageStatus Status { get; set; }
    public bool IsReadByStudent { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
}

public class StudentInboxViewModel
{
    public ContactMessageStatus? StatusFilter { get; set; }
    public int TotalCount { get; set; }
    public int UnreadCount { get; set; }
    public int PendingCount { get; set; }
    public List<StudentInboxMessageItemViewModel> Messages { get; set; } = [];
}

public class StudentReplyFormViewModel
{
    public int MessageId { get; set; }

    [Required(ErrorMessage = "Përgjigjja është e detyrueshme.")]
    [StringLength(2500, MinimumLength = 5, ErrorMessage = "Përgjigjja duhet të ketë së paku 5 karaktere.")]
    [Display(Name = "Përgjigjja juaj")]
    public string ReplyText { get; set; } = string.Empty;
}

public class StudentMessageDetailViewModel
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoPath { get; set; }
    public string? CompanyCity { get; set; }
    public string? CompanyIndustry { get; set; }
    public string? CompanyWebsite { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactMessageStatus Status { get; set; }
    public string? StudentReply { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public StudentReplyFormViewModel ReplyForm { get; set; } = new();
}

public class CompanySentMessageItemViewModel
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentInitials { get; set; } = string.Empty;
    public string? StudentProfilePhotoPath { get; set; }
    public string? StudentUniversity { get; set; }
    public string? StudentStudyProgram { get; set; }
    public string? StudentCity { get; set; }
    public bool CanViewStudentProfile { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string MessagePreview { get; set; } = string.Empty;
    public ContactMessageStatus Status { get; set; }
    public string? StudentReplyPreview { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
}

public class CompanySentMessagesViewModel
{
    public ContactMessageStatus? StatusFilter { get; set; }
    public int TotalSentCount { get; set; }
    public int PendingCount { get; set; }
    public int RepliedCount { get; set; }
    public int DeclinedCount { get; set; }
    public List<CompanySentMessageItemViewModel> Messages { get; set; } = [];
}

public class CompanySentMessageDetailViewModel
{
    public int Id { get; set; }
    public int StudentProfileId { get; set; }
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentInitials { get; set; } = string.Empty;
    public string? StudentProfilePhotoPath { get; set; }
    public string? StudentUniversity { get; set; }
    public string? StudentStudyProgram { get; set; }
    public string? StudentCity { get; set; }
    public bool CanViewStudentProfile { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactMessageStatus Status { get; set; }
    public string? StudentReply { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
}
