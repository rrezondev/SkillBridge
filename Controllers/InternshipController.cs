using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.Services;
using SkillBridge.ViewModels;

namespace SkillBridge.Controllers;

public class InternshipController : Controller
{
    private readonly InternshipService _internshipService;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public InternshipController(
        InternshipService internshipService,
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _internshipService = internshipService;
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] InternshipFilterViewModel filter)
    {
        var model = await _internshipService.SearchInternshipsAsync(filter);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        var isAdmin = User.IsInRole(AppRoles.Admin);

        var internship = await _internshipService.GetInternshipDetailsAsync(id, includeUnpublished: true);
        if (internship == null)
        {
            return NotFound();
        }

        var isOwnerCompany = User.IsInRole(AppRoles.Company) && internship.CompanyProfile.UserId == userId;
        var isPubliclyVisible = internship.ApprovalStatus == ApprovalStatus.Approved
                                && internship.IsActive
                                && internship.CompanyProfile.User.IsActive;

        if (!isPubliclyVisible && !isAdmin && !isOwnerCompany)
        {
            return NotFound();
        }

        var model = new InternshipDetailsViewModel
        {
            Internship = internship,
            RelatedInternships = await _internshipService.GetRelatedInternshipsAsync(internship.Id, internship.CategoryId),
            ApplyForm = new ApplyInternshipViewModel { InternshipId = internship.Id }
        };

        if (User.Identity?.IsAuthenticated == true && User.IsInRole(AppRoles.Student) && userId != null)
        {
            var student = await _context.StudentProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student != null)
            {
                model.IsStudent = true;
                model.StudentHasCv = !string.IsNullOrWhiteSpace(student.CvFileName);

                var existingApp = await _context.InternshipApplications
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.InternshipId == internship.Id && a.StudentProfileId == student.Id);

                if (existingApp != null)
                {
                    model.HasAlreadyApplied = true;
                    model.ExistingApplication = existingApp;
                }
            }
        }

        return View(model);
    }
}
