using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.Services;
using SkillBridge.ViewModels;

namespace SkillBridge.Controllers;

[Authorize]
public class ApplicationController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationService _applicationService;
    private readonly FileStorageService _fileStorageService;

    public ApplicationController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        ApplicationService applicationService,
        FileStorageService fileStorageService)
    {
        _context = context;
        _userManager = userManager;
        _applicationService = applicationService;
        _fileStorageService = fileStorageService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Student)]
    public async Task<IActionResult> Apply(ApplyInternshipViewModel model)
    {
        var userId = _userManager.GetUserId(User)!;
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student == null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Ju lutemi shkruani një mesazh motivues të vlefshëm (së paku 20 karaktere).";
            return RedirectToAction("Details", "Internship", new { id = model.InternshipId });
        }

        var (success, message) = await _applicationService.SubmitApplicationAsync(
            student.Id,
            model.InternshipId,
            model.MotivationMessage);

        if (success)
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction("MyApplications", "Student");
        }

        TempData["ErrorMessage"] = message;
        return RedirectToAction("Details", "Internship", new { id = model.InternshipId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Student)]
    public async Task<IActionResult> Withdraw(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
        if (student == null)
        {
            return Forbid();
        }

        var (success, message) = await _applicationService.WithdrawApplicationAsync(id, student.Id);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;

        return RedirectToAction("MyApplications", "Student");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadCv(int studentProfileId)
    {
        var userId = _userManager.GetUserId(User)!;
        var student = await _context.StudentProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studentProfileId);

        if (student == null || string.IsNullOrWhiteSpace(student.CvFileName))
        {
            return NotFound("CV-ja e studentit nuk u gjet.");
        }

        var isAuthorized = false;

        if (User.IsInRole(AppRoles.Admin))
        {
            isAuthorized = true;
        }
        else if (User.IsInRole(AppRoles.Student) && student.UserId == userId)
        {
            isAuthorized = true;
        }
        else if (User.IsInRole(AppRoles.Company))
        {
            var company = await _context.CompanyProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (company != null)
            {
                isAuthorized = await _applicationService.CanCompanyAccessStudentCvAsync(company.Id, student.Id);
            }
        }

        if (!isAuthorized)
        {
            return Forbid();
        }

        var fullPath = _fileStorageService.GetCvFullPath(student.CvFileName);
        if (fullPath == null)
        {
            return NotFound("Skedari i CV-së nuk ekziston në server.");
        }

        Response.Headers.Append("X-Content-Type-Options", "nosniff");
        var downloadName = string.IsNullOrWhiteSpace(student.CvOriginalFileName)
            ? $"CV_{student.FirstName}_{student.LastName}.pdf"
            : student.CvOriginalFileName;

        var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
        return File(fileBytes, "application/pdf", downloadName);
    }
}
