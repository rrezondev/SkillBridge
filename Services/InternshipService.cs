using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Helpers;
using SkillBridge.Models;
using SkillBridge.ViewModels;

namespace SkillBridge.Services;

public class InternshipService
{
    private readonly ApplicationDbContext _context;

    public InternshipService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HomeViewModel> GetHomePageDataAsync()
    {
        var today = DateTime.UtcNow.Date;

        var activeQuery = _context.Internships
            .AsNoTracking()
            .Where(i => i.ApprovalStatus == ApprovalStatus.Approved
                        && i.IsActive
                        && i.ApplicationDeadline >= today
                        && i.CompanyProfile.User.IsActive);

        var featured = await activeQuery
            .Include(i => i.CompanyProfile)
            .Include(i => i.Category)
            .Include(i => i.InternshipSkills)
                .ThenInclude(isk => isk.Skill)
            .OrderByDescending(i => i.IsFeatured)
            .ThenByDescending(i => i.CreatedAt)
            .Take(6)
            .ToListAsync();

        var categories = await _context.InternshipCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new CategorySummaryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                IconClass = c.IconClass,
                ActiveInternshipCount = c.Internships.Count(i =>
                    i.ApprovalStatus == ApprovalStatus.Approved
                    && i.IsActive
                    && i.ApplicationDeadline >= today
                    && i.CompanyProfile.User.IsActive)
            })
            .OrderByDescending(c => c.ActiveInternshipCount)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return new HomeViewModel
        {
            FeaturedInternships = featured,
            Categories = categories,
            ActiveInternshipsCount = await activeQuery.CountAsync(),
            CompaniesCount = await _context.CompanyProfiles.CountAsync(c => c.User.IsActive),
            StudentsCount = await _context.StudentProfiles.CountAsync(s => s.User.IsActive),
            ApplicationsCount = await _context.InternshipApplications.CountAsync()
        };
    }

    public async Task<InternshipListViewModel> SearchInternshipsAsync(InternshipFilterViewModel filter)
    {
        var today = DateTime.UtcNow.Date;
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 24);

        var query = _context.Internships
            .AsNoTracking()
            .Include(i => i.CompanyProfile)
            .Include(i => i.Category)
            .Include(i => i.InternshipSkills)
                .ThenInclude(isk => isk.Skill)
            .Where(i => i.ApprovalStatus == ApprovalStatus.Approved
                        && i.IsActive
                        && i.ApplicationDeadline >= today
                        && i.CompanyProfile.User.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(i =>
                i.Title.ToLower().Contains(term) ||
                i.Description.ToLower().Contains(term) ||
                i.Requirements.ToLower().Contains(term) ||
                i.Responsibilities.ToLower().Contains(term) ||
                i.City.ToLower().Contains(term) ||
                i.CompanyProfile.CompanyName.ToLower().Contains(term) ||
                i.Category.Name.ToLower().Contains(term) ||
                i.InternshipSkills.Any(isk => isk.Skill.Name.ToLower().Contains(term)));
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(i => i.CategoryId == filter.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            query = query.Where(i => i.City == filter.City);
        }

        if (filter.WorkArrangement.HasValue)
        {
            query = query.Where(i => i.WorkArrangement == filter.WorkArrangement.Value);
        }

        if (filter.MaxDurationMonths.HasValue)
        {
            query = query.Where(i => i.DurationMonths <= filter.MaxDurationMonths.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.DeadlineWindow))
        {
            var maxDate = filter.DeadlineWindow switch
            {
                "7days" => today.AddDays(7),
                "14days" => today.AddDays(14),
                "30days" => today.AddDays(30),
                _ => (DateTime?)null
            };

            if (maxDate.HasValue)
            {
                var endExclusive = maxDate.Value.AddDays(1);
                query = query.Where(i => i.ApplicationDeadline < endExclusive);
            }
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Min(page, totalPages);

        var items = await query
            .OrderByDescending(i => i.IsFeatured)
            .ThenByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var categories = await _context.InternshipCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        filter.Page = page;
        filter.PageSize = pageSize;

        return new InternshipListViewModel
        {
            Filter = filter,
            Internships = items,
            Categories = categories,
            Cities = KosovoConstants.Cities,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<Internship?> GetInternshipDetailsAsync(int id, bool includeUnpublished = false)
    {
        var query = _context.Internships
            .AsNoTracking()
            .Include(i => i.CompanyProfile)
                .ThenInclude(c => c.User)
            .Include(i => i.Category)
            .Include(i => i.InternshipSkills)
                .ThenInclude(isk => isk.Skill)
            .AsQueryable();

        if (!includeUnpublished)
        {
            query = query.Where(i => i.ApprovalStatus == ApprovalStatus.Approved
                                     && i.IsActive
                                     && i.CompanyProfile.User.IsActive);
        }

        return await query.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Internship>> GetRelatedInternshipsAsync(int internshipId, int categoryId, int take = 3)
    {
        var today = DateTime.UtcNow.Date;

        return await _context.Internships
            .AsNoTracking()
            .Include(i => i.CompanyProfile)
            .Include(i => i.Category)
            .Where(i => i.Id != internshipId
                        && i.CategoryId == categoryId
                        && i.ApprovalStatus == ApprovalStatus.Approved
                        && i.IsActive
                        && i.ApplicationDeadline >= today
                        && i.CompanyProfile.User.IsActive)
            .OrderByDescending(i => i.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task<List<Internship>> GetRecommendedForStudentAsync(int studentProfileId, int take = 4)
    {
        var today = DateTime.UtcNow.Date;

        var appliedIds = await _context.InternshipApplications
            .AsNoTracking()
            .Where(a => a.StudentProfileId == studentProfileId)
            .Select(a => a.InternshipId)
            .ToListAsync();

        var studentSkillIds = await _context.StudentSkills
            .AsNoTracking()
            .Where(ss => ss.StudentProfileId == studentProfileId)
            .Select(ss => ss.SkillId)
            .ToListAsync();

        return await _context.Internships
            .AsNoTracking()
            .Include(i => i.CompanyProfile)
            .Include(i => i.Category)
            .Include(i => i.InternshipSkills)
                .ThenInclude(isk => isk.Skill)
            .Where(i => i.ApprovalStatus == ApprovalStatus.Approved
                        && i.IsActive
                        && i.ApplicationDeadline >= today
                        && i.CompanyProfile.User.IsActive
                        && !appliedIds.Contains(i.Id))
            .OrderByDescending(i => i.InternshipSkills.Count(isk => studentSkillIds.Contains(isk.SkillId)))
            .ThenByDescending(i => i.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task<InternshipFormViewModel> BuildInternshipFormAsync(InternshipFormViewModel? existing = null)
    {
        var model = existing ?? new InternshipFormViewModel();
        model.AvailableCategories = await _context.InternshipCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        model.AvailableSkills = await _context.Skills
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return model;
    }

    public async Task<Internship> CreateInternshipAsync(int companyProfileId, InternshipFormViewModel model)
    {
        var internship = new Internship
        {
            CompanyProfileId = companyProfileId,
            CategoryId = model.CategoryId,
            Title = model.Title.Trim(),
            City = model.City.Trim(),
            WorkArrangement = model.WorkArrangement,
            DurationMonths = model.DurationMonths,
            IsPaid = model.IsPaid,
            MonthlyStipendEur = model.IsPaid ? model.MonthlyStipendEur : null,
            OpenPositions = model.OpenPositions,
            ApplicationDeadline = model.ApplicationDeadline.Date,
            Description = model.Description.Trim(),
            Responsibilities = model.Responsibilities.Trim(),
            Requirements = model.Requirements.Trim(),
            IsActive = model.IsActive,
            ApprovalStatus = ApprovalStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var skillIds = await ResolveSkillIdsAsync(model.SelectedSkillIds, model.AdditionalSkills);
        foreach (var skillId in skillIds)
        {
            internship.InternshipSkills.Add(new InternshipSkill { SkillId = skillId });
        }

        _context.Internships.Add(internship);
        await _context.SaveChangesAsync();
        return internship;
    }

    public async Task<bool> UpdateInternshipAsync(int companyProfileId, InternshipFormViewModel model)
    {
        var internship = await _context.Internships
            .Include(i => i.InternshipSkills)
            .FirstOrDefaultAsync(i => i.Id == model.Id && i.CompanyProfileId == companyProfileId);

        if (internship == null)
        {
            return false;
        }

        internship.CategoryId = model.CategoryId;
        internship.Title = model.Title.Trim();
        internship.City = model.City.Trim();
        internship.WorkArrangement = model.WorkArrangement;
        internship.DurationMonths = model.DurationMonths;
        internship.IsPaid = model.IsPaid;
        internship.MonthlyStipendEur = model.IsPaid ? model.MonthlyStipendEur : null;
        internship.OpenPositions = model.OpenPositions;
        internship.ApplicationDeadline = model.ApplicationDeadline.Date;
        internship.Description = model.Description.Trim();
        internship.Responsibilities = model.Responsibilities.Trim();
        internship.Requirements = model.Requirements.Trim();
        internship.IsActive = model.IsActive;
        internship.UpdatedAt = DateTime.UtcNow;

        // If previously rejected, editing returns it to pending moderation.
        if (internship.ApprovalStatus == ApprovalStatus.Rejected)
        {
            internship.ApprovalStatus = ApprovalStatus.Pending;
            internship.AdminNote = null;
        }

        var skillIds = await ResolveSkillIdsAsync(model.SelectedSkillIds, model.AdditionalSkills);
        internship.InternshipSkills.Clear();
        foreach (var skillId in skillIds)
        {
            internship.InternshipSkills.Add(new InternshipSkill
            {
                InternshipId = internship.Id,
                SkillId = skillId
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<List<int>> ResolveSkillIdsAsync(List<int> selectedIds, string? additionalSkills)
    {
        var resultIds = selectedIds.Distinct().ToHashSet();

        if (!string.IsNullOrWhiteSpace(additionalSkills))
        {
            var names = additionalSkills
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(n => n.Length is >= 1 and <= 80)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var name in names)
            {
                var existing = await _context.Skills
                    .FirstOrDefaultAsync(s => s.Name.ToLower() == name.ToLower());

                if (existing == null)
                {
                    existing = new Skill { Name = name };
                    _context.Skills.Add(existing);
                    await _context.SaveChangesAsync();
                }

                resultIds.Add(existing.Id);
            }
        }

        return resultIds.ToList();
    }
}
