using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.Services;
using SkillBridge.ViewModels;

namespace SkillBridge.Controllers;

[Authorize(Roles = AppRoles.Student)]
public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InternshipService _internshipService;
    private readonly FileStorageService _fileStorageService;
    private readonly ContactMessageService _contactMessageService;

    public StudentController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        InternshipService internshipService,
        FileStorageService fileStorageService,
        ContactMessageService contactMessageService)
    {
        _context = context;
        _userManager = userManager;
        _internshipService = internshipService;
        _fileStorageService = fileStorageService;
        _contactMessageService = contactMessageService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var student = await GetCurrentStudentAsync(includeDetails: true);
        if (student == null) return Forbid();

        var (completion, missing) = CalculateProfileCompletion(student);

        var applications = await _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.Internship)
                .ThenInclude(i => i.CompanyProfile)
            .Include(a => a.Internship)
                .ThenInclude(i => i.Category)
            .Where(a => a.StudentProfileId == student.Id)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        var inbox = await _contactMessageService.GetStudentInboxAsync(student.Id);

        var model = new StudentDashboardViewModel
        {
            Profile = student,
            ProfileCompletionPercentage = completion,
            MissingProfileFields = missing,
            TotalApplications = applications.Count(a => a.Status != ApplicationStatus.Withdrawn),
            SubmittedCount = applications.Count(a => a.Status == ApplicationStatus.Submitted),
            UnderReviewCount = applications.Count(a => a.Status == ApplicationStatus.UnderReview),
            AcceptedCount = applications.Count(a => a.Status == ApplicationStatus.Accepted),
            RecentApplications = applications.Take(5).ToList(),
            RecommendedInternships = await _internshipService.GetRecommendedForStudentAsync(student.Id, 4),
            TotalMessagesCount = inbox.TotalCount,
            UnreadMessagesCount = inbox.UnreadCount,
            PendingMessagesCount = inbox.PendingCount,
            RecentMessages = inbox.Messages.Take(4).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var student = await GetCurrentStudentAsync(includeDetails: true);
        if (student == null) return Forbid();

        var model = new StudentProfileEditViewModel
        {
            StudentProfileId = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber,
            City = student.City,
            University = student.University,
            StudyProgram = student.StudyProgram,
            AcademicYear = student.AcademicYear,
            Bio = student.Bio,
            Languages = student.Languages,
            Availability = student.Availability,
            IsProfileVisibleToCompanies = student.IsProfileVisibleToCompanies,
            AllowCompaniesToDownloadCv = student.AllowCompaniesToDownloadCv,
            CurrentProfilePhotoPath = student.ProfilePhotoPath,
            IsProfileEligibleForDiscovery = IsProfileSufficientForDiscovery(student),
            CurrentCvOriginalFileName = student.CvOriginalFileName,
            CurrentCvUploadedAt = student.CvUploadedAt,
            HasCv = !string.IsNullOrWhiteSpace(student.CvFileName)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(StudentProfileEditViewModel model)
    {
        var student = await GetCurrentStudentAsync(includeDetails: true);
        if (student == null) return Forbid();

        if (!ModelState.IsValid)
        {
            PopulateProfileViewReadOnlyFields(model, student);
            return View(model);
        }

        if (model.ProfilePhotoFile != null && model.ProfilePhotoFile.Length > 0)
        {
            var (photoOk, photoPath, photoError) = await _fileStorageService.SaveStudentPhotoAsync(model.ProfilePhotoFile);
            if (!photoOk)
            {
                ModelState.AddModelError(nameof(model.ProfilePhotoFile), photoError!);
                PopulateProfileViewReadOnlyFields(model, student);
                return View(model);
            }

            _fileStorageService.DeleteStudentPhoto(student.ProfilePhotoPath);
            student.ProfilePhotoPath = photoPath;
        }

        if (model.CvFile != null && model.CvFile.Length > 0)
        {
            var (success, storedName, error) = await _fileStorageService.SaveCvPdfAsync(model.CvFile);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.CvFile), error!);
                PopulateProfileViewReadOnlyFields(model, student);
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(student.CvFileName))
            {
                _fileStorageService.DeleteCv(student.CvFileName);
            }

            student.CvFileName = storedName;
            student.CvOriginalFileName = Path.GetFileName(model.CvFile.FileName);
            student.CvUploadedAt = DateTime.UtcNow;
        }

        student.FirstName = model.FirstName.Trim();
        student.LastName = model.LastName.Trim();
        student.Email = model.Email.Trim();
        student.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        student.City = string.IsNullOrWhiteSpace(model.City) ? null : model.City.Trim();
        student.University = string.IsNullOrWhiteSpace(model.University) ? null : model.University.Trim();
        student.StudyProgram = string.IsNullOrWhiteSpace(model.StudyProgram) ? null : model.StudyProgram.Trim();
        student.AcademicYear = string.IsNullOrWhiteSpace(model.AcademicYear) ? null : model.AcademicYear.Trim();
        student.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();
        student.Languages = string.IsNullOrWhiteSpace(model.Languages) ? null : model.Languages.Trim();
        student.Availability = model.Availability;
        student.IsProfileVisibleToCompanies = model.IsProfileVisibleToCompanies;
        student.AllowCompaniesToDownloadCv = model.AllowCompaniesToDownloadCv;
        student.UpdatedAt = DateTime.UtcNow;

        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            user.FirstName = student.FirstName;
            user.LastName = student.LastName;
            await _userManager.UpdateAsync(user);
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Profili juaj u përditësua me sukses.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePhoto()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        if (!string.IsNullOrWhiteSpace(student.ProfilePhotoPath))
        {
            _fileStorageService.DeleteStudentPhoto(student.ProfilePhotoPath);
            student.ProfilePhotoPath = null;
            student.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Fotoja e profilit u fshi.";
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCv()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        if (!string.IsNullOrWhiteSpace(student.CvFileName))
        {
            _fileStorageService.DeleteCv(student.CvFileName);
            student.CvFileName = null;
            student.CvOriginalFileName = null;
            student.CvUploadedAt = null;
            student.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "CV-ja u fshi nga profili juaj.";
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Skills()
    {
        var student = await GetCurrentStudentAsync(includeDetails: true);
        if (student == null) return Forbid();

        var currentSkillIds = student.StudentSkills.Select(ss => ss.SkillId).ToHashSet();
        var suggested = await _context.Skills
            .AsNoTracking()
            .Where(s => !currentSkillIds.Contains(s.Id))
            .OrderBy(s => s.Name)
            .ToListAsync();

        var model = new StudentSkillsViewModel
        {
            CurrentSkills = student.StudentSkills.OrderBy(ss => ss.Skill.Name).ToList(),
            SuggestedSkills = suggested
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSkill(StudentSkillsViewModel model)
    {
        var student = await GetCurrentStudentAsync(includeDetails: true);
        if (student == null) return Forbid();

        if (string.IsNullOrWhiteSpace(model.SkillName))
        {
            TempData["ErrorMessage"] = "Ju lutemi shkruani ose zgjidhni një aftësi.";
            return RedirectToAction(nameof(Skills));
        }

        var normalizedName = model.SkillName.Trim();
        var skill = await _context.Skills
            .FirstOrDefaultAsync(s => s.Name.ToLower() == normalizedName.ToLower());

        if (skill == null)
        {
            skill = new Skill { Name = normalizedName };
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();
        }

        var exists = student.StudentSkills.Any(ss => ss.SkillId == skill.Id);
        if (exists)
        {
            TempData["ErrorMessage"] = $"Aftësia \"{skill.Name}\" është tashmë në profilin tuaj.";
            return RedirectToAction(nameof(Skills));
        }

        _context.StudentSkills.Add(new StudentSkill
        {
            StudentProfileId = student.Id,
            SkillId = skill.Id,
            ProficiencyLevel = string.IsNullOrWhiteSpace(model.ProficiencyLevel) ? "Mesatar" : model.ProficiencyLevel.Trim()
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Aftësia \"{skill.Name}\" u shtua me sukses.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveSkill(int skillId)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        var entry = await _context.StudentSkills
            .FirstOrDefaultAsync(ss => ss.StudentProfileId == student.Id && ss.SkillId == skillId);

        if (entry != null)
        {
            _context.StudentSkills.Remove(entry);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Aftësia u hoq nga profili juaj.";
        }

        return RedirectToAction(nameof(Skills));
    }

    [HttpGet]
    public async Task<IActionResult> MyApplications()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        var applications = await _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.Internship)
                .ThenInclude(i => i.CompanyProfile)
            .Include(a => a.Internship)
                .ThenInclude(i => i.Category)
            .Where(a => a.StudentProfileId == student.Id)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        return View(applications);
    }

    [HttpGet]
    public async Task<IActionResult> Messages(ContactMessageStatus? status)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        var model = await _contactMessageService.GetStudentInboxAsync(student.Id, status);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> MessageDetails(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        var model = await _contactMessageService.GetStudentMessageDetailsAsync(id, student.Id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReplyMessage(StudentReplyFormViewModel model)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        if (!ModelState.IsValid)
        {
            var detail = await _contactMessageService.GetStudentMessageDetailsAsync(model.MessageId, student.Id);
            if (detail == null)
            {
                return NotFound();
            }

            detail.ReplyForm = model;
            return View("MessageDetails", detail);
        }

        var (success, isNotFound, message) = await _contactMessageService.ReplyToMessageAsync(
            model.MessageId,
            student.Id,
            model.ReplyText);

        if (isNotFound)
        {
            return NotFound();
        }

        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(MessageDetails), new { id = model.MessageId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeclineMessage(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null) return Forbid();

        var (success, isNotFound, message) = await _contactMessageService.DeclineMessageAsync(id, student.Id);
        if (isNotFound)
        {
            return NotFound();
        }

        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(MessageDetails), new { id });
    }

    private async Task<StudentProfile?> GetCurrentStudentAsync(bool includeDetails = false)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return null;

        var query = _context.StudentProfiles.AsQueryable();
        if (includeDetails)
        {
            query = query
                .Include(s => s.StudentSkills)
                    .ThenInclude(ss => ss.Skill);
        }

        return await query.FirstOrDefaultAsync(s => s.UserId == userId);
    }

    private static bool IsProfileSufficientForDiscovery(StudentProfile student)
    {
        return !string.IsNullOrWhiteSpace(student.FirstName)
               && !string.IsNullOrWhiteSpace(student.LastName)
               && !string.IsNullOrWhiteSpace(student.City)
               && !string.IsNullOrWhiteSpace(student.University)
               && !string.IsNullOrWhiteSpace(student.StudyProgram)
               && !string.IsNullOrWhiteSpace(student.AcademicYear)
               && !string.IsNullOrWhiteSpace(student.Bio)
               && student.StudentSkills.Count > 0;
    }

    private static void PopulateProfileViewReadOnlyFields(StudentProfileEditViewModel model, StudentProfile student)
    {
        model.StudentProfileId = student.Id;
        model.CurrentProfilePhotoPath = student.ProfilePhotoPath;
        model.IsProfileEligibleForDiscovery = IsProfileSufficientForDiscovery(student);
        model.CurrentCvOriginalFileName = student.CvOriginalFileName;
        model.CurrentCvUploadedAt = student.CvUploadedAt;
        model.HasCv = !string.IsNullOrWhiteSpace(student.CvFileName);
    }

    private static (int Percent, List<string> Missing) CalculateProfileCompletion(StudentProfile student)
    {
        var checks = new (bool Done, string Label)[]
        {
            (!string.IsNullOrWhiteSpace(student.FirstName) && !string.IsNullOrWhiteSpace(student.LastName), "Emri dhe mbiemri"),
            (!string.IsNullOrWhiteSpace(student.PhoneNumber), "Numri i telefonit"),
            (!string.IsNullOrWhiteSpace(student.City), "Qyteti"),
            (!string.IsNullOrWhiteSpace(student.University), "Universiteti"),
            (!string.IsNullOrWhiteSpace(student.StudyProgram), "Programi studimor"),
            (!string.IsNullOrWhiteSpace(student.AcademicYear), "Viti akademik"),
            (!string.IsNullOrWhiteSpace(student.Bio), "Biografia e shkurtër"),
            (student.StudentSkills.Count > 0, "Së paku një aftësi"),
            (!string.IsNullOrWhiteSpace(student.CvFileName), "Ngarkimi i CV-së (PDF)")
        };

        var completed = checks.Count(c => c.Done);
        var percent = (int)Math.Round((completed / (double)checks.Length) * 100);
        var missing = checks.Where(c => !c.Done).Select(c => c.Label).ToList();

        return (percent, missing);
    }
}
