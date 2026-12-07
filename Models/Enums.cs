using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Company = "Company";
    public const string Student = "Student";
}

public enum WorkArrangement
{
    [Display(Name = "Në zyrë")]
    OnSite = 0,

    [Display(Name = "Online (Remote)")]
    Remote = 1,

    [Display(Name = "Hibride")]
    Hybrid = 2
}

public enum ApprovalStatus
{
    [Display(Name = "Në pritje")]
    Pending = 0,

    [Display(Name = "E aprovuar")]
    Approved = 1,

    [Display(Name = "E refuzuar")]
    Rejected = 2
}

public enum ApplicationStatus
{
    [Display(Name = "I dërguar")]
    Submitted = 0,

    [Display(Name = "Në shqyrtim")]
    UnderReview = 1,

    [Display(Name = "I pranuar")]
    Accepted = 2,

    [Display(Name = "I refuzuar")]
    Rejected = 3,

    [Display(Name = "I tërhequr")]
    Withdrawn = 4
}

public enum InternshipAvailability
{
    [Display(Name = "Menjëherë i/e gatshme")]
    Immediately = 0,

    [Display(Name = "Me orar të shkurtuar (Part-time)")]
    PartTime = 1,

    [Display(Name = "Me orar të plotë (Full-time)")]
    FullTime = 2,

    [Display(Name = "Praktikë verore / Fleksibile")]
    SummerOrFlexible = 3,

    [Display(Name = "Jo i/e disponueshëm aktualisht")]
    NotAvailable = 4
}

public enum ContactMessageStatus
{
    [Display(Name = "Në pritje")]
    Pending = 0,

    [Display(Name = "U përgjigj")]
    Replied = 1,

    [Display(Name = "Refuzuar")]
    Declined = 2
}
