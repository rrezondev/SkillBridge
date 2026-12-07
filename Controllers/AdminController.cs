using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Helpers;
using SkillBridge.Models;
using SkillBridge.ViewModels;

namespace SkillBridge.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var recentUsersRaw = await _context.Users
            .AsNoTracking()
            .Include(u => u.StudentProfile)
            .Include(u => u.CompanyProfile)
            .OrderByDescending(u => u.CreatedAt)
            .Take(8)
            .ToListAsync();

        var recentUsers = new List<AdminUserItemViewModel>();
        foreach (var user in recentUsersRaw)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Përdorues";
            recentUsers.Add(new AdminUserItemViewModel
            {
                Id = user.Id,
                FullName = user.CompanyProfile?.CompanyName ?? $"{user.FirstName} {user.LastName}",
                Email = user.Email ?? string.Empty,
                Role = role,
                Detail = user.CompanyProfile?.City ?? user.StudentProfile?.University,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        var model = new AdminDashboardViewModel
        {
            TotalStudents = await _context.StudentProfiles.CountAsync(),
            TotalCompanies = await _context.CompanyProfiles.CountAsync(),
            TotalInternships = await _context.Internships.CountAsync(),
            PendingInternshipsCount = await _context.Internships.CountAsync(i => i.ApprovalStatus == ApprovalStatus.Pending),
            TotalApplications = await _context.InternshipApplications.CountAsync(),
            RecentUsers = recentUsers,
            PendingInternships = await _context.Internships
                .AsNoTracking()
                .Include(i => i.CompanyProfile)
                .Include(i => i.Category)
                .Where(i => i.ApprovalStatus == ApprovalStatus.Pending)
                .OrderByDescending(i => i.CreatedAt)
                .Take(6)
                .ToListAsync(),
            LatestInternships = await _context.Internships
                .AsNoTracking()
                .Include(i => i.CompanyProfile)
                .Include(i => i.Category)
                .OrderByDescending(i => i.CreatedAt)
                .Take(6)
                .ToListAsync(),
            RecentApplications = await _context.InternshipApplications
                .AsNoTracking()
                .Include(a => a.StudentProfile)
                .Include(a => a.Internship)
                    .ThenInclude(i => i.CompanyProfile)
                .OrderByDescending(a => a.AppliedAt)
                .Take(6)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? role, string? search)
    {
        var usersQuery = _context.Users
            .AsNoTracking()
            .Include(u => u.StudentProfile)
            .Include(u => u.CompanyProfile)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            usersQuery = usersQuery.Where(u =>
                (u.Email != null && u.Email.ToLower().Contains(term)) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term) ||
                (u.CompanyProfile != null && u.CompanyProfile.CompanyName.ToLower().Contains(term)));
        }

        var users = await usersQuery
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        var items = new List<AdminUserItemViewModel>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var userRole = roles.FirstOrDefault() ?? "Përdorues";

            if (!string.IsNullOrWhiteSpace(role) && !string.Equals(userRole, role, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            items.Add(new AdminUserItemViewModel
            {
                Id = u.Id,
                FullName = u.CompanyProfile != null
                    ? $"{u.CompanyProfile.CompanyName} ({u.FirstName} {u.LastName})"
                    : $"{u.FirstName} {u.LastName}",
                Email = u.Email ?? string.Empty,
                Role = userRole,
                Detail = u.CompanyProfile != null
                    ? $"{u.CompanyProfile.City} • {u.CompanyProfile.Industry}"
                    : u.StudentProfile != null
                        ? $"{u.StudentProfile.City} • {u.StudentProfile.University}"
                        : "Administrator i sistemit",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });
        }

        return View(new AdminUsersViewModel
        {
            RoleFilter = role,
            Search = search,
            Users = items
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserActive(string id)
    {
        var currentAdminId = _userManager.GetUserId(User);
        if (id == currentAdminId)
        {
            TempData["ErrorMessage"] = "Nuk mund të çaktivizoni llogarinë tuaj të administratorit.";
            return RedirectToAction(nameof(Users));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        TempData["SuccessMessage"] = user.IsActive
            ? $"Llogaria {user.Email} u aktivizua."
            : $"Llogaria {user.Email} u çaktivizua.";

        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Internships(ApprovalStatus? status, bool onlyExpired = false, string? search = null)
    {
        var today = DateTime.UtcNow.Date;
        var query = _context.Internships
            .AsNoTracking()
            .Include(i => i.CompanyProfile)
            .Include(i => i.Category)
            .Include(i => i.Applications)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(i => i.ApprovalStatus == status.Value);
        }

        if (onlyExpired)
        {
            query = query.Where(i => i.ApplicationDeadline < today);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(i =>
                i.Title.ToLower().Contains(term) ||
                i.CompanyProfile.CompanyName.ToLower().Contains(term) ||
                i.City.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(i => i.ApprovalStatus == ApprovalStatus.Pending ? 0 : 1)
            .ThenByDescending(i => i.CreatedAt)
            .ToListAsync();

        return View(new AdminInternshipsViewModel
        {
            StatusFilter = status,
            OnlyExpired = onlyExpired,
            Search = search,
            Internships = list
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveInternship(int id)
    {
        var internship = await _context.Internships.FindAsync(id);
        if (internship == null) return NotFound();

        internship.ApprovalStatus = ApprovalStatus.Approved;
        internship.AdminNote = null;
        internship.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Shpallja \"{internship.Title}\" u aprovua dhe u publikua.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectInternship(int id, string? adminNote)
    {
        var internship = await _context.Internships.FindAsync(id);
        if (internship == null) return NotFound();

        internship.ApprovalStatus = ApprovalStatus.Rejected;
        internship.AdminNote = string.IsNullOrWhiteSpace(adminNote)
            ? "Shpallja nuk i plotëson standardet e platformës."
            : adminNote.Trim();
        internship.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Shpallja \"{internship.Title}\" u refuzua.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFeatured(int id)
    {
        var internship = await _context.Internships.FindAsync(id);
        if (internship == null) return NotFound();

        internship.IsFeatured = !internship.IsFeatured;
        internship.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = internship.IsFeatured
            ? "Shpallja u shënua si e veçuar në ballinë."
            : "Shpallja u hoq nga lista e të veçuarave.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInternship(int id)
    {
        var internship = await _context.Internships.FindAsync(id);
        if (internship == null) return NotFound();

        _context.Internships.Remove(internship);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Shpallja u fshi përgjithmonë nga platforma.";
        return RedirectToAction(nameof(Internships));
    }

    [HttpGet]
    public async Task<IActionResult> Applications(ApplicationStatus? status, string? search)
    {
        var query = _context.InternshipApplications
            .AsNoTracking()
            .Include(a => a.StudentProfile)
            .Include(a => a.Internship)
                .ThenInclude(i => i.CompanyProfile)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a =>
                a.StudentProfile.FirstName.ToLower().Contains(term) ||
                a.StudentProfile.LastName.ToLower().Contains(term) ||
                a.Internship.Title.ToLower().Contains(term) ||
                a.Internship.CompanyProfile.CompanyName.ToLower().Contains(term));
        }

        var applications = await query
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        return View(new AdminApplicationsViewModel
        {
            StatusFilter = status,
            Search = search,
            Applications = applications
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var application = await _context.InternshipApplications.FindAsync(id);
        if (application == null) return NotFound();

        _context.InternshipApplications.Remove(application);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Aplikimi u fshi me sukses.";
        return RedirectToAction(nameof(Applications));
    }

    [HttpGet]
    public async Task<IActionResult> Categories(int? editId)
    {
        var categories = await _context.InternshipCategories
            .AsNoTracking()
            .Include(c => c.Internships)
            .OrderBy(c => c.Name)
            .ToListAsync();

        var form = new AdminCategoryFormViewModel();
        if (editId.HasValue)
        {
            var existing = categories.FirstOrDefault(c => c.Id == editId.Value);
            if (existing != null)
            {
                form = new AdminCategoryFormViewModel
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Description = existing.Description,
                    IconClass = existing.IconClass,
                    IsActive = existing.IsActive
                };
            }
        }

        return View(new AdminCategoryViewModel
        {
            Categories = categories,
            Form = form
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory([Bind(Prefix = "Form")] AdminCategoryFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _context.InternshipCategories
                .AsNoTracking()
                .Include(c => c.Internships)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View("Categories", new AdminCategoryViewModel { Categories = categories, Form = form });
        }

        var name = form.Name.Trim();
        var slug = DisplayExtensions.GenerateSlug(name);

        if (form.Id == 0)
        {
            var duplicate = await _context.InternshipCategories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower() || c.Slug == slug);
            if (duplicate)
            {
                TempData["ErrorMessage"] = "Ekziston tashmë një kategori me këtë emër.";
                return RedirectToAction(nameof(Categories));
            }

            _context.InternshipCategories.Add(new InternshipCategory
            {
                Name = name,
                Slug = slug,
                Description = string.IsNullOrWhiteSpace(form.Description) ? null : form.Description.Trim(),
                IconClass = string.IsNullOrWhiteSpace(form.IconClass) ? "bi-briefcase" : form.IconClass.Trim(),
                IsActive = form.IsActive
            });
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kategoria u krijua me sukses.";
        }
        else
        {
            var existing = await _context.InternshipCategories.FindAsync(form.Id);
            if (existing == null) return NotFound();

            var duplicate = await _context.InternshipCategories
                .AnyAsync(c => c.Id != form.Id && (c.Name.ToLower() == name.ToLower() || c.Slug == slug));
            if (duplicate)
            {
                TempData["ErrorMessage"] = "Ekziston tashmë një kategori tjetër me këtë emër.";
                return RedirectToAction(nameof(Categories), new { editId = form.Id });
            }

            existing.Name = name;
            existing.Slug = slug;
            existing.Description = string.IsNullOrWhiteSpace(form.Description) ? null : form.Description.Trim();
            existing.IconClass = string.IsNullOrWhiteSpace(form.IconClass) ? "bi-briefcase" : form.IconClass.Trim();
            existing.IsActive = form.IsActive;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Kategoria u përditësua me sukses.";
        }

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.InternshipCategories
            .Include(c => c.Internships)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return NotFound();

        if (category.Internships.Count > 0)
        {
            TempData["ErrorMessage"] = "Kjo kategori nuk mund të fshihet sepse ka praktika të lidhura me të. Mund ta çaktivizoni atë.";
            return RedirectToAction(nameof(Categories));
        }

        _context.InternshipCategories.Remove(category);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Kategoria u fshi me sukses.";
        return RedirectToAction(nameof(Categories));
    }
}
