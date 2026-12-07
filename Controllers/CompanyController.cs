using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.Services;
using SkillBridge.ViewModels;

namespace SkillBridge.Controllers;

[Authorize(Roles = AppRoles.Company)]
public class CompanyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly InternshipService _internshipService;
    private readonly ApplicationService _applicationService;
    private readonly FileStorageService _fileStorageService;
    private readonly StudentDiscoveryService _studentDiscoveryService;
    private readonly ContactMessageService _contactMessageService;

    public CompanyController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        InternshipService internshipService,
        ApplicationService applicationService,
        FileStorageService fileStorageService,
        StudentDiscoveryService studentDiscoveryService,
        ContactMessageService contactMessageService)
    {
        _context = context;
        _userManager = userManager;
        _internshipService = internshipService;
        _applicationService = applicationService;
        _fileStorageService = fileStorageService;
        _studentDiscoveryService = studentDiscoveryService;
        _contactMessageService = contactMessageService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var internships = await _context.Internships
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.Applications)
            .Where(i => i.CompanyProfileId == company.Id)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var applications = await _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.Internship)
            .Include(a => a.StudentProfile)
            .Where(a => a.Internship.CompanyProfileId == company.Id && a.Status != ApplicationStatus.Withdrawn)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        var sentMessages = await _contactMessageService.GetCompanySentMessagesAsync(company.Id);

        var model = new CompanyDashboardViewModel
        {
            Company = company,
            TotalInternships = internships.Count,
            ActiveApprovedInternships = internships.Count(i =>
                i.ApprovalStatus == ApprovalStatus.Approved && i.IsActive && !i.IsExpired),
            PendingApprovalInternships = internships.Count(i => i.ApprovalStatus == ApprovalStatus.Pending),
            TotalApplicants = applications.Count,
            PendingApplications = applications.Count(a =>
                a.Status == ApplicationStatus.Submitted || a.Status == ApplicationStatus.UnderReview),
            RecentApplications = applications.Take(6).ToList(),
            Internships = internships.Take(5).ToList(),
            TotalSentMessagesCount = sentMessages.TotalSentCount,
            RepliedMessagesCount = sentMessages.RepliedCount,
            PendingMessagesCount = sentMessages.PendingCount,
            RecentSentMessages = sentMessages.Messages.Take(4).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var model = new CompanyProfileEditViewModel
        {
            CompanyName = company.CompanyName,
            Description = company.Description,
            Industry = company.Industry,
            City = company.City,
            Website = company.Website,
            ContactEmail = company.ContactEmail,
            CurrentLogoPath = company.LogoPath
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(CompanyProfileEditViewModel model)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        if (!ModelState.IsValid)
        {
            model.CurrentLogoPath = company.LogoPath;
            return View(model);
        }

        if (model.LogoFile != null && model.LogoFile.Length > 0)
        {
            var (success, publicPath, error) = await _fileStorageService.SaveCompanyLogoAsync(model.LogoFile);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.LogoFile), error!);
                model.CurrentLogoPath = company.LogoPath;
                return View(model);
            }

            _fileStorageService.DeleteCompanyLogo(company.LogoPath);
            company.LogoPath = publicPath;
        }

        company.CompanyName = model.CompanyName.Trim();
        company.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        company.Industry = string.IsNullOrWhiteSpace(model.Industry) ? null : model.Industry.Trim();
        company.City = string.IsNullOrWhiteSpace(model.City) ? null : model.City.Trim();
        company.Website = string.IsNullOrWhiteSpace(model.Website) ? null : model.Website.Trim();
        company.ContactEmail = model.ContactEmail.Trim();
        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Profili i kompanisë u përditësua me sukses.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public async Task<IActionResult> Internships()
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var internships = await _context.Internships
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.Applications)
            .Where(i => i.CompanyProfileId == company.Id)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return View(internships);
    }

    [HttpGet]
    public async Task<IActionResult> CreateInternship()
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var model = await _internshipService.BuildInternshipFormAsync(new InternshipFormViewModel
        {
            City = company.City ?? "Prishtinë",
            ApplicationDeadline = DateTime.Today.AddMonths(1)
        });

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInternship(InternshipFormViewModel model)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        if (model.ApplicationDeadline.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.ApplicationDeadline), "Afati i aplikimit nuk mund të jetë në të kaluarën.");
        }

        if (!ModelState.IsValid)
        {
            await _internshipService.BuildInternshipFormAsync(model);
            return View(model);
        }

        await _internshipService.CreateInternshipAsync(company.Id, model);
        TempData["SuccessMessage"] = "Shpallja e praktikës u krijua dhe u dërgua për aprovim nga administratori.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpGet]
    public async Task<IActionResult> EditInternship(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var internship = await _context.Internships
            .AsNoTracking()
            .Include(i => i.InternshipSkills)
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyProfileId == company.Id);

        if (internship == null)
        {
            return NotFound();
        }

        var model = await _internshipService.BuildInternshipFormAsync(new InternshipFormViewModel
        {
            Id = internship.Id,
            Title = internship.Title,
            CategoryId = internship.CategoryId,
            City = internship.City,
            WorkArrangement = internship.WorkArrangement,
            DurationMonths = internship.DurationMonths,
            IsPaid = internship.IsPaid,
            MonthlyStipendEur = internship.MonthlyStipendEur,
            OpenPositions = internship.OpenPositions,
            ApplicationDeadline = internship.ApplicationDeadline,
            Description = internship.Description,
            Responsibilities = internship.Responsibilities,
            Requirements = internship.Requirements,
            SelectedSkillIds = internship.InternshipSkills.Select(isk => isk.SkillId).ToList(),
            IsActive = internship.IsActive
        });

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditInternship(InternshipFormViewModel model)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        if (!ModelState.IsValid)
        {
            await _internshipService.BuildInternshipFormAsync(model);
            return View(model);
        }

        var updated = await _internshipService.UpdateInternshipAsync(company.Id, model);
        if (!updated)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Shpallja e praktikës u përditësua me sukses.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleInternshipActive(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var internship = await _context.Internships
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyProfileId == company.Id);

        if (internship == null)
        {
            return NotFound();
        }

        internship.IsActive = !internship.IsActive;
        internship.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = internship.IsActive
            ? "Shpallja u aktivizua përsëri."
            : "Shpallja u çaktivizua dhe nuk shfaqet në listën publike.";

        return RedirectToAction(nameof(Internships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInternship(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var internship = await _context.Internships
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyProfileId == company.Id);

        if (internship == null)
        {
            return NotFound();
        }

        _context.Internships.Remove(internship);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Shpallja u fshi me sukses.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpGet]
    public async Task<IActionResult> Applicants(int? internshipId, ApplicationStatus? status)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var companyInternships = await _context.Internships
            .AsNoTracking()
            .Where(i => i.CompanyProfileId == company.Id)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var query = _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.Internship)
            .Include(a => a.StudentProfile)
                .ThenInclude(s => s.StudentSkills)
                    .ThenInclude(ss => ss.Skill)
            .Where(a => a.Internship.CompanyProfileId == company.Id);

        if (internshipId.HasValue)
        {
            query = query.Where(a => a.InternshipId == internshipId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        var applications = await query
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        var model = new CompanyApplicantsViewModel
        {
            InternshipId = internshipId,
            StatusFilter = status,
            CompanyInternships = companyInternships,
            Applications = applications
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ReviewApplication(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var application = await _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.Internship)
                .ThenInclude(i => i.Category)
            .Include(a => a.StudentProfile)
                .ThenInclude(s => s.StudentSkills)
                    .ThenInclude(ss => ss.Skill)
            .FirstOrDefaultAsync(a => a.Id == id && a.Internship.CompanyProfileId == company.Id);

        if (application == null)
        {
            return NotFound();
        }

        var model = new CompanyApplicationDetailViewModel
        {
            Application = application,
            NewStatus = application.Status,
            CompanyNotes = application.CompanyNotes
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateApplicationStatus(int id, ApplicationStatus newStatus, string? companyNotes)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var (success, message) = await _applicationService.UpdateApplicationStatusAsync(
            id,
            company.Id,
            newStatus,
            companyNotes);

        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(ReviewApplication), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Students([FromQuery] StudentDiscoveryFilterViewModel filter)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var model = await _studentDiscoveryService.SearchStudentsAsync(filter);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> StudentDetails(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var student = await _studentDiscoveryService.GetPublicStudentDetailsAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        student.ContactForm = new ContactStudentFormViewModel
        {
            StudentProfileId = student.Id
        };

        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactStudent(ContactStudentFormViewModel model)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var student = await _studentDiscoveryService.GetPublicStudentDetailsAsync(model.StudentProfileId);
        if (student == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            student.ContactForm = model;
            student.OpenContactModal = true;
            return View("StudentDetails", student);
        }

        var (success, message) = await _contactMessageService.SendContactRequestAsync(
            company.Id,
            model.StudentProfileId,
            model.Subject,
            model.Message);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, message);
            student.ContactForm = model;
            student.OpenContactModal = true;
            return View("StudentDetails", student);
        }

        TempData["SuccessMessage"] = message;
        return RedirectToAction(nameof(StudentDetails), new { id = model.StudentProfileId });
    }

    [HttpGet]
    public async Task<IActionResult> SentMessages(ContactMessageStatus? status)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var model = await _contactMessageService.GetCompanySentMessagesAsync(company.Id, status);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> SentMessageDetails(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company == null) return Forbid();

        var model = await _contactMessageService.GetCompanySentMessageDetailsAsync(id, company.Id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    private async Task<CompanyProfile?> GetCurrentCompanyAsync()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return null;

        return await _context.CompanyProfiles.FirstOrDefaultAsync(c => c.UserId == userId);
    }
}
