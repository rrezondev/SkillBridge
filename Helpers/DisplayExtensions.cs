using SkillBridge.Models;

namespace SkillBridge.Helpers;

public static class DisplayExtensions
{
    public static string ToAlbanian(this WorkArrangement arrangement) => arrangement switch
    {
        WorkArrangement.OnSite => "Në zyrë",
        WorkArrangement.Remote => "Online (Remote)",
        WorkArrangement.Hybrid => "Hibride",
        _ => arrangement.ToString()
    };

    public static string ToBadgeClass(this WorkArrangement arrangement) => arrangement switch
    {
        WorkArrangement.OnSite => "badge-arrangement-onsite",
        WorkArrangement.Remote => "badge-arrangement-remote",
        WorkArrangement.Hybrid => "badge-arrangement-hybrid",
        _ => "bg-secondary"
    };

    public static string ToAlbanian(this ApprovalStatus status) => status switch
    {
        ApprovalStatus.Pending => "Në pritje",
        ApprovalStatus.Approved => "E aprovuar",
        ApprovalStatus.Rejected => "E refuzuar",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this ApprovalStatus status) => status switch
    {
        ApprovalStatus.Pending => "bg-warning text-dark",
        ApprovalStatus.Approved => "bg-success",
        ApprovalStatus.Rejected => "bg-danger",
        _ => "bg-secondary"
    };

    public static string ToAlbanian(this ApplicationStatus status) => status switch
    {
        ApplicationStatus.Submitted => "I dërguar",
        ApplicationStatus.UnderReview => "Në shqyrtim",
        ApplicationStatus.Accepted => "I pranuar",
        ApplicationStatus.Rejected => "I refuzuar",
        ApplicationStatus.Withdrawn => "I tërhequr",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this ApplicationStatus status) => status switch
    {
        ApplicationStatus.Submitted => "bg-primary",
        ApplicationStatus.UnderReview => "bg-warning text-dark",
        ApplicationStatus.Accepted => "bg-success",
        ApplicationStatus.Rejected => "bg-danger",
        ApplicationStatus.Withdrawn => "bg-secondary",
        _ => "bg-secondary"
    };

    public static string ToAlbanian(this InternshipAvailability availability) => availability switch
    {
        InternshipAvailability.Immediately => "Menjëherë i/e gatshme",
        InternshipAvailability.PartTime => "Part-time",
        InternshipAvailability.FullTime => "Full-time",
        InternshipAvailability.SummerOrFlexible => "Verore / Fleksibile",
        InternshipAvailability.NotAvailable => "Jo i/e disponueshëm",
        _ => availability.ToString()
    };

    public static string ToBadgeClass(this InternshipAvailability availability) => availability switch
    {
        InternshipAvailability.Immediately => "bg-success-subtle text-success border border-success-subtle",
        InternshipAvailability.PartTime => "bg-primary-subtle text-primary border border-primary-subtle",
        InternshipAvailability.FullTime => "bg-info-subtle text-info-emphasis border border-info-subtle",
        InternshipAvailability.SummerOrFlexible => "bg-warning-subtle text-warning-emphasis border border-warning-subtle",
        InternshipAvailability.NotAvailable => "bg-secondary-subtle text-secondary border border-secondary-subtle",
        _ => "bg-secondary"
    };

    public static string ToAlbanian(this ContactMessageStatus status) => status switch
    {
        ContactMessageStatus.Pending => "Në pritje",
        ContactMessageStatus.Replied => "U përgjigj",
        ContactMessageStatus.Declined => "Refuzuar",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this ContactMessageStatus status) => status switch
    {
        ContactMessageStatus.Pending => "bg-warning text-dark",
        ContactMessageStatus.Replied => "bg-success",
        ContactMessageStatus.Declined => "bg-danger",
        _ => "bg-secondary"
    };

    public static string FormatStipend(bool isPaid, decimal? stipendEur)
    {
        if (!isPaid)
        {
            return "Pa pagesë (Përvojë pune)";
        }

        if (stipendEur.HasValue && stipendEur.Value > 0)
        {
            return $"{stipendEur.Value:0.##} EUR / muaj";
        }

        return "Me pagesë (Sipas marrëveshjes)";
    }

    public static string GenerateSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Guid.NewGuid().ToString("N")[..8];
        }

        var normalized = input.Trim().ToLowerInvariant()
            .Replace("ë", "e")
            .Replace("ç", "c")
            .Replace("&", "dhe");

        var chars = normalized.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        return slug.Trim('-');
    }
}
