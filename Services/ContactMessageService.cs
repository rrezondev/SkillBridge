using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.ViewModels;

namespace SkillBridge.Services;

public class ContactMessageService
{
    private readonly ApplicationDbContext _context;

    public ContactMessageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> SendContactRequestAsync(
        int companyProfileId,
        int studentProfileId,
        string subject,
        string message)
    {
        var companyActive = await _context.CompanyProfiles
            .AsNoTracking()
            .AnyAsync(c => c.Id == companyProfileId && c.User.IsActive);

        if (!companyActive)
        {
            return (false, "Llogaria e kompanisë nuk është aktive.");
        }

        var studentDiscoverable = await _context.StudentProfiles
            .AsNoTracking()
            .AnyAsync(s => s.Id == studentProfileId
                           && s.User.IsActive
                           && s.IsProfileVisibleToCompanies
                           && !string.IsNullOrWhiteSpace(s.FirstName)
                           && !string.IsNullOrWhiteSpace(s.LastName)
                           && !string.IsNullOrWhiteSpace(s.City)
                           && !string.IsNullOrWhiteSpace(s.University)
                           && !string.IsNullOrWhiteSpace(s.StudyProgram)
                           && !string.IsNullOrWhiteSpace(s.AcademicYear)
                           && !string.IsNullOrWhiteSpace(s.Bio)
                           && s.StudentSkills.Any());

        if (!studentDiscoverable)
        {
            return (false, "Ky student nuk është i disponueshëm për kontaktim.");
        }

        var trimmedSubject = subject.Trim();
        var trimmedMessage = message.Trim();

        if (trimmedSubject.Length < 3 || trimmedSubject.Length > 200)
        {
            return (false, "Titulli duhet të ketë nga 3 deri në 200 karaktere.");
        }

        if (trimmedMessage.Length < 10 || trimmedMessage.Length > 2500)
        {
            return (false, "Mesazhi duhet të ketë nga 10 deri në 2500 karaktere.");
        }

        var contactMessage = new StudentContactMessage
        {
            CompanyProfileId = companyProfileId,
            StudentProfileId = studentProfileId,
            Subject = trimmedSubject,
            Message = trimmedMessage,
            Status = ContactMessageStatus.Pending,
            IsReadByStudent = false,
            SentAt = DateTime.UtcNow
        };

        _context.StudentContactMessages.Add(contactMessage);
        await _context.SaveChangesAsync();

        return (true, "Mesazhi u dërgua me sukses te studenti.");
    }

    public async Task<StudentInboxViewModel> GetStudentInboxAsync(
        int studentProfileId,
        ContactMessageStatus? statusFilter = null)
    {
        var baseQuery = _context.StudentContactMessages
            .AsNoTracking()
            .Where(m => m.StudentProfileId == studentProfileId);

        var totalCount = await baseQuery.CountAsync();
        var unreadCount = await baseQuery.CountAsync(m => !m.IsReadByStudent);
        var pendingCount = await baseQuery.CountAsync(m => m.Status == ContactMessageStatus.Pending);

        var filteredQuery = statusFilter.HasValue
            ? baseQuery.Where(m => m.Status == statusFilter.Value)
            : baseQuery;

        var rawItems = await filteredQuery
            .OrderByDescending(m => m.SentAt)
            .Select(m => new
            {
                m.Id,
                m.CompanyProfile.CompanyName,
                m.CompanyProfile.LogoPath,
                m.CompanyProfile.City,
                m.CompanyProfile.Industry,
                m.Subject,
                m.Message,
                m.Status,
                m.IsReadByStudent,
                m.SentAt,
                m.RespondedAt
            })
            .ToListAsync();

        var items = rawItems.Select(m => new StudentInboxMessageItemViewModel
        {
            Id = m.Id,
            CompanyName = m.CompanyName,
            CompanyLogoPath = m.LogoPath,
            CompanyCity = m.City,
            CompanyIndustry = m.Industry,
            Subject = m.Subject,
            MessagePreview = m.Message.Length > 140 ? m.Message[..140] + "..." : m.Message,
            Status = m.Status,
            IsReadByStudent = m.IsReadByStudent,
            SentAt = m.SentAt,
            RespondedAt = m.RespondedAt
        }).ToList();

        return new StudentInboxViewModel
        {
            StatusFilter = statusFilter,
            TotalCount = totalCount,
            UnreadCount = unreadCount,
            PendingCount = pendingCount,
            Messages = items
        };
    }

    public async Task<StudentMessageDetailViewModel?> GetStudentMessageDetailsAsync(int messageId, int studentProfileId)
    {
        var message = await _context.StudentContactMessages
            .Include(m => m.CompanyProfile)
            .FirstOrDefaultAsync(m => m.Id == messageId && m.StudentProfileId == studentProfileId);

        if (message == null)
        {
            return null;
        }

        if (!message.IsReadByStudent)
        {
            message.IsReadByStudent = true;
            message.ReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return new StudentMessageDetailViewModel
        {
            Id = message.Id,
            CompanyName = message.CompanyProfile.CompanyName,
            CompanyLogoPath = message.CompanyProfile.LogoPath,
            CompanyCity = message.CompanyProfile.City,
            CompanyIndustry = message.CompanyProfile.Industry,
            CompanyWebsite = message.CompanyProfile.Website,
            Subject = message.Subject,
            Message = message.Message,
            Status = message.Status,
            StudentReply = message.StudentReply,
            SentAt = message.SentAt,
            ReadAt = message.ReadAt,
            RespondedAt = message.RespondedAt,
            ReplyForm = new StudentReplyFormViewModel
            {
                MessageId = message.Id
            }
        };
    }

    public async Task<(bool Success, bool IsNotFound, string Message)> ReplyToMessageAsync(
        int messageId,
        int studentProfileId,
        string replyText)
    {
        var message = await _context.StudentContactMessages
            .FirstOrDefaultAsync(m => m.Id == messageId && m.StudentProfileId == studentProfileId);

        if (message == null)
        {
            return (false, true, "Mesazhi nuk u gjet ose nuk keni autorizim për të vepruar.");
        }

        if (message.Status == ContactMessageStatus.Declined)
        {
            return (false, false, "Kërkesa e refuzuar nuk mund të marrë përgjigje.");
        }

        if (message.Status == ContactMessageStatus.Replied)
        {
            return (false, false, "Ju jeni përgjigjur tashmë këtij mesazhi.");
        }

        var trimmedReply = replyText.Trim();
        if (trimmedReply.Length < 5 || trimmedReply.Length > 2500)
        {
            return (false, false, "Përgjigjja duhet të ketë nga 5 deri në 2500 karaktere.");
        }

        var now = DateTime.UtcNow;
        message.StudentReply = trimmedReply;
        message.Status = ContactMessageStatus.Replied;
        message.IsReadByStudent = true;
        message.ReadAt ??= now;
        message.RespondedAt = now;

        await _context.SaveChangesAsync();
        return (true, false, "Përgjigjja juaj u dërgua me sukses te kompania.");
    }

    public async Task<(bool Success, bool IsNotFound, string Message)> DeclineMessageAsync(int messageId, int studentProfileId)
    {
        var message = await _context.StudentContactMessages
            .FirstOrDefaultAsync(m => m.Id == messageId && m.StudentProfileId == studentProfileId);

        if (message == null)
        {
            return (false, true, "Mesazhi nuk u gjet ose nuk keni autorizim për të vepruar.");
        }

        if (message.Status == ContactMessageStatus.Replied)
        {
            return (false, false, "Nuk mund të refuzoni një kërkesë së cilës i jeni përgjigjur tashmë.");
        }

        if (message.Status == ContactMessageStatus.Declined)
        {
            return (false, false, "Kjo kërkesë e kontaktit është refuzuar tashmë.");
        }

        var now = DateTime.UtcNow;
        message.Status = ContactMessageStatus.Declined;
        message.IsReadByStudent = true;
        message.ReadAt ??= now;
        message.RespondedAt = now;

        await _context.SaveChangesAsync();
        return (true, false, "Kërkesa e kontaktit u refuzua.");
    }

    public async Task<CompanySentMessagesViewModel> GetCompanySentMessagesAsync(
        int companyProfileId,
        ContactMessageStatus? statusFilter = null)
    {
        var baseQuery = _context.StudentContactMessages
            .AsNoTracking()
            .Where(m => m.CompanyProfileId == companyProfileId);

        var totalSent = await baseQuery.CountAsync();
        var pendingCount = await baseQuery.CountAsync(m => m.Status == ContactMessageStatus.Pending);
        var repliedCount = await baseQuery.CountAsync(m => m.Status == ContactMessageStatus.Replied);
        var declinedCount = await baseQuery.CountAsync(m => m.Status == ContactMessageStatus.Declined);

        var filteredQuery = statusFilter.HasValue
            ? baseQuery.Where(m => m.Status == statusFilter.Value)
            : baseQuery;

        // Project strictly non-private student fields (never Email or PhoneNumber).
        var rawItems = await filteredQuery
            .OrderByDescending(m => m.SentAt)
            .Select(m => new
            {
                m.Id,
                m.StudentProfileId,
                m.StudentProfile.FirstName,
                m.StudentProfile.LastName,
                m.StudentProfile.ProfilePhotoPath,
                m.StudentProfile.University,
                m.StudentProfile.StudyProgram,
                m.StudentProfile.City,
                CanViewStudentProfile = m.StudentProfile.User.IsActive
                                        && m.StudentProfile.IsProfileVisibleToCompanies
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.City)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.University)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.StudyProgram)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.AcademicYear)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.Bio)
                                        && m.StudentProfile.StudentSkills.Any(),
                m.Subject,
                m.Message,
                m.Status,
                m.StudentReply,
                m.SentAt,
                m.RespondedAt
            })
            .ToListAsync();

        var items = rawItems.Select(m => new CompanySentMessageItemViewModel
        {
            Id = m.Id,
            StudentProfileId = m.StudentProfileId,
            StudentFullName = $"{m.FirstName} {m.LastName}",
            StudentInitials = BuildInitials(m.FirstName, m.LastName),
            StudentProfilePhotoPath = m.ProfilePhotoPath,
            StudentUniversity = m.University,
            StudentStudyProgram = m.StudyProgram,
            StudentCity = m.City,
            CanViewStudentProfile = m.CanViewStudentProfile,
            Subject = m.Subject,
            MessagePreview = m.Message.Length > 130 ? m.Message[..130] + "..." : m.Message,
            Status = m.Status,
            StudentReplyPreview = string.IsNullOrWhiteSpace(m.StudentReply)
                ? null
                : (m.StudentReply.Length > 130 ? m.StudentReply[..130] + "..." : m.StudentReply),
            SentAt = m.SentAt,
            RespondedAt = m.RespondedAt
        }).ToList();

        return new CompanySentMessagesViewModel
        {
            StatusFilter = statusFilter,
            TotalSentCount = totalSent,
            PendingCount = pendingCount,
            RepliedCount = repliedCount,
            DeclinedCount = declinedCount,
            Messages = items
        };
    }

    public async Task<CompanySentMessageDetailViewModel?> GetCompanySentMessageDetailsAsync(
        int messageId,
        int companyProfileId)
    {
        // Project strictly non-private student fields (never Email or PhoneNumber).
        var message = await _context.StudentContactMessages
            .AsNoTracking()
            .Where(m => m.Id == messageId && m.CompanyProfileId == companyProfileId)
            .Select(m => new
            {
                m.Id,
                m.StudentProfileId,
                m.StudentProfile.FirstName,
                m.StudentProfile.LastName,
                m.StudentProfile.ProfilePhotoPath,
                m.StudentProfile.University,
                m.StudentProfile.StudyProgram,
                m.StudentProfile.City,
                CanViewStudentProfile = m.StudentProfile.User.IsActive
                                        && m.StudentProfile.IsProfileVisibleToCompanies
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.City)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.University)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.StudyProgram)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.AcademicYear)
                                        && !string.IsNullOrWhiteSpace(m.StudentProfile.Bio)
                                        && m.StudentProfile.StudentSkills.Any(),
                m.Subject,
                m.Message,
                m.Status,
                m.StudentReply,
                m.SentAt,
                m.RespondedAt
            })
            .FirstOrDefaultAsync();

        if (message == null)
        {
            return null;
        }

        return new CompanySentMessageDetailViewModel
        {
            Id = message.Id,
            StudentProfileId = message.StudentProfileId,
            StudentFullName = $"{message.FirstName} {message.LastName}",
            StudentInitials = BuildInitials(message.FirstName, message.LastName),
            StudentProfilePhotoPath = message.ProfilePhotoPath,
            StudentUniversity = message.University,
            StudentStudyProgram = message.StudyProgram,
            StudentCity = message.City,
            CanViewStudentProfile = message.CanViewStudentProfile,
            Subject = message.Subject,
            Message = message.Message,
            Status = message.Status,
            StudentReply = message.StudentReply,
            SentAt = message.SentAt,
            RespondedAt = message.RespondedAt
        };
    }

    private static string BuildInitials(string firstName, string lastName)
    {
        var f = string.IsNullOrWhiteSpace(firstName) ? 'S' : char.ToUpperInvariant(firstName.Trim()[0]);
        var l = string.IsNullOrWhiteSpace(lastName) ? 'B' : char.ToUpperInvariant(lastName.Trim()[0]);
        return $"{f}{l}";
    }
}
