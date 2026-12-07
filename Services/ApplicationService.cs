using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Services;

public class ApplicationService
{
    private readonly ApplicationDbContext _context;

    public ApplicationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> SubmitApplicationAsync(
        int studentProfileId,
        int internshipId,
        string motivationMessage)
    {
        var today = DateTime.UtcNow.Date;

        var internship = await _context.Internships
            .Include(i => i.CompanyProfile)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(i => i.Id == internshipId);

        if (internship == null ||
            internship.ApprovalStatus != ApprovalStatus.Approved ||
            !internship.IsActive ||
            !internship.CompanyProfile.User.IsActive)
        {
            return (false, "Kjo praktikë nuk është më e disponueshme për aplikim.");
        }

        if (internship.ApplicationDeadline.Date < today)
        {
            return (false, "Afati për aplikim në këtë praktikë ka skaduar.");
        }

        var alreadyApplied = await _context.InternshipApplications
            .AnyAsync(a => a.InternshipId == internshipId && a.StudentProfileId == studentProfileId);

        if (alreadyApplied)
        {
            return (false, "Ju keni aplikuar tashmë për këtë praktikë.");
        }

        var application = new InternshipApplication
        {
            InternshipId = internshipId,
            StudentProfileId = studentProfileId,
            MotivationMessage = motivationMessage.Trim(),
            Status = ApplicationStatus.Submitted,
            AppliedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.InternshipApplications.Add(application);
        await _context.SaveChangesAsync();

        return (true, "Aplikimi juaj u dërgua me sukses!");
    }

    public async Task<(bool Success, string Message)> WithdrawApplicationAsync(int applicationId, int studentProfileId)
    {
        var application = await _context.InternshipApplications
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.StudentProfileId == studentProfileId);

        if (application == null)
        {
            return (false, "Aplikimi nuk u gjet.");
        }

        if (application.Status != ApplicationStatus.Submitted && application.Status != ApplicationStatus.UnderReview)
        {
            return (false, "Ky aplikim nuk mund të tërhiqet sepse procesi i vlerësimit është finalizuar.");
        }

        application.Status = ApplicationStatus.Withdrawn;
        application.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, "Aplikimi u tërhoq me sukses.");
    }

    public async Task<(bool Success, string Message)> UpdateApplicationStatusAsync(
        int applicationId,
        int companyProfileId,
        ApplicationStatus newStatus,
        string? companyNotes)
    {
        var application = await _context.InternshipApplications
            .Include(a => a.Internship)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Internship.CompanyProfileId == companyProfileId);

        if (application == null)
        {
            return (false, "Aplikimi nuk u gjet ose nuk keni autorizim për ta menaxhuar.");
        }

        if (application.Status == ApplicationStatus.Withdrawn)
        {
            return (false, "Aplikimi është tërhequr nga studenti dhe statusi nuk mund të ndryshohet.");
        }

        if (newStatus == ApplicationStatus.Withdrawn)
        {
            return (false, "Kompania nuk mund ta vendosë statusin si i tërhequr.");
        }

        application.Status = newStatus;
        application.CompanyNotes = string.IsNullOrWhiteSpace(companyNotes) ? null : companyNotes.Trim();
        application.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, "Statusi i aplikimit u përditësua me sukses.");
    }

    public async Task<bool> CanCompanyAccessStudentCvAsync(int companyProfileId, int studentProfileId)
    {
        var hasApplied = await _context.InternshipApplications
            .AnyAsync(a => a.StudentProfileId == studentProfileId &&
                           a.Internship.CompanyProfileId == companyProfileId);

        if (hasApplied)
        {
            return true;
        }

        // In Student Discovery, CV download is allowed only if the student explicitly enabled
        // both profile visibility and CV download permission, and their profile is complete & active.
        return await _context.StudentProfiles
            .AnyAsync(s => s.Id == studentProfileId
                           && s.User.IsActive
                           && s.IsProfileVisibleToCompanies
                           && s.AllowCompaniesToDownloadCv
                           && !string.IsNullOrWhiteSpace(s.City)
                           && !string.IsNullOrWhiteSpace(s.University)
                           && !string.IsNullOrWhiteSpace(s.StudyProgram)
                           && !string.IsNullOrWhiteSpace(s.AcademicYear)
                           && !string.IsNullOrWhiteSpace(s.Bio)
                           && s.StudentSkills.Any());
    }
}
