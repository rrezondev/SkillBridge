using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Helpers;
using SkillBridge.Models;
using SkillBridge.ViewModels;

namespace SkillBridge.Services;

public class StudentDiscoveryService
{
    private readonly ApplicationDbContext _context;

    public StudentDiscoveryService(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<StudentProfile> BaseDiscoverableQuery()
    {
        return _context.StudentProfiles
            .AsNoTracking()
            .Where(s => s.User.IsActive
                        && s.IsProfileVisibleToCompanies
                        && !string.IsNullOrWhiteSpace(s.FirstName)
                        && !string.IsNullOrWhiteSpace(s.LastName)
                        && !string.IsNullOrWhiteSpace(s.City)
                        && !string.IsNullOrWhiteSpace(s.University)
                        && !string.IsNullOrWhiteSpace(s.StudyProgram)
                        && !string.IsNullOrWhiteSpace(s.AcademicYear)
                        && !string.IsNullOrWhiteSpace(s.Bio)
                        && s.StudentSkills.Any());
    }

    public async Task<StudentDiscoveryListViewModel> SearchStudentsAsync(StudentDiscoveryFilterViewModel filter)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 24);

        var baseQuery = BaseDiscoverableQuery();
        var query = baseQuery;

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(term) ||
                s.LastName.ToLower().Contains(term) ||
                (s.FirstName + " " + s.LastName).ToLower().Contains(term) ||
                s.StudyProgram!.ToLower().Contains(term) ||
                s.StudentSkills.Any(ss => ss.Skill.Name.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            query = query.Where(s => s.City == filter.City);
        }

        if (!string.IsNullOrWhiteSpace(filter.University))
        {
            query = query.Where(s => s.University == filter.University);
        }

        if (!string.IsNullOrWhiteSpace(filter.StudyProgram))
        {
            query = query.Where(s => s.StudyProgram == filter.StudyProgram);
        }

        if (filter.SkillId.HasValue)
        {
            query = query.Where(s => s.StudentSkills.Any(ss => ss.SkillId == filter.SkillId.Value));
        }

        if (filter.Availability.HasValue)
        {
            query = query.Where(s => s.Availability == filter.Availability.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Min(page, totalPages);

        var projectedStudents = await query
            .OrderByDescending(s => s.UpdatedAt)
            .ThenBy(s => s.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new
            {
                s.Id,
                s.FirstName,
                s.LastName,
                s.ProfilePhotoPath,
                University = s.University!,
                StudyProgram = s.StudyProgram!,
                AcademicYear = s.AcademicYear!,
                City = s.City!,
                Bio = s.Bio!,
                s.Availability,
                Skills = s.StudentSkills
                    .OrderBy(ss => ss.Skill.Name)
                    .Select(ss => new StudentSkillBadgeViewModel
                    {
                        Name = ss.Skill.Name,
                        ProficiencyLevel = ss.ProficiencyLevel
                    })
                    .ToList()
            })
            .ToListAsync();

        var studentCards = projectedStudents.Select(s => new StudentCardViewModel
        {
            Id = s.Id,
            FullName = $"{s.FirstName} {s.LastName}",
            Initials = BuildInitials(s.FirstName, s.LastName),
            ProfilePhotoPath = s.ProfilePhotoPath,
            University = s.University,
            StudyProgram = s.StudyProgram,
            AcademicYear = s.AcademicYear,
            City = s.City,
            ShortBio = s.Bio.Length > 140 ? s.Bio[..140] + "..." : s.Bio,
            Availability = s.Availability,
            Skills = s.Skills
        }).ToList();

        var studyPrograms = await baseQuery
            .Select(s => s.StudyProgram!)
            .Distinct()
            .OrderBy(p => p)
            .ToListAsync();

        var skills = await _context.Skills
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        filter.Page = page;
        filter.PageSize = pageSize;

        return new StudentDiscoveryListViewModel
        {
            Filter = filter,
            Students = studentCards,
            Cities = KosovoConstants.Cities,
            Universities = KosovoConstants.Universities,
            StudyPrograms = studyPrograms,
            Skills = skills,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<PublicStudentDetailViewModel?> GetPublicStudentDetailsAsync(int studentProfileId)
    {
        var student = await BaseDiscoverableQuery()
            .Where(s => s.Id == studentProfileId)
            .Select(s => new
            {
                s.Id,
                s.FirstName,
                s.LastName,
                s.ProfilePhotoPath,
                University = s.University!,
                StudyProgram = s.StudyProgram!,
                AcademicYear = s.AcademicYear!,
                City = s.City!,
                Bio = s.Bio!,
                s.Languages,
                s.Availability,
                s.AllowCompaniesToDownloadCv,
                HasCv = s.CvFileName != null && s.CvFileName != "",
                s.CvOriginalFileName,
                Skills = s.StudentSkills
                    .OrderBy(ss => ss.Skill.Name)
                    .Select(ss => new StudentSkillBadgeViewModel
                    {
                        Name = ss.Skill.Name,
                        ProficiencyLevel = ss.ProficiencyLevel
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (student == null)
        {
            return null;
        }

        var canDownloadCv = student.AllowCompaniesToDownloadCv && student.HasCv;

        return new PublicStudentDetailViewModel
        {
            Id = student.Id,
            FullName = $"{student.FirstName} {student.LastName}",
            Initials = BuildInitials(student.FirstName, student.LastName),
            ProfilePhotoPath = student.ProfilePhotoPath,
            University = student.University,
            StudyProgram = student.StudyProgram,
            AcademicYear = student.AcademicYear,
            City = student.City,
            Bio = student.Bio,
            Languages = student.Languages,
            Availability = student.Availability,
            Skills = student.Skills,
            CanDownloadCv = canDownloadCv,
            CvOriginalFileName = canDownloadCv ? student.CvOriginalFileName : null
        };
    }

    private static string BuildInitials(string firstName, string lastName)
    {
        var f = string.IsNullOrWhiteSpace(firstName) ? 'S' : char.ToUpperInvariant(firstName.Trim()[0]);
        var l = string.IsNullOrWhiteSpace(lastName) ? 'B' : char.ToUpperInvariant(lastName.Trim()[0]);
        return $"{f}{l}";
    }
}
