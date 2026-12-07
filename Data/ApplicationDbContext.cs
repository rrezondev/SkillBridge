using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Models;

namespace SkillBridge.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<InternshipCategory> InternshipCategories => Set<InternshipCategory>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<StudentSkill> StudentSkills => Set<StudentSkill>();
    public DbSet<InternshipSkill> InternshipSkills => Set<InternshipSkill>();
    public DbSet<Internship> Internships => Set<Internship>();
    public DbSet<InternshipApplication> InternshipApplications => Set<InternshipApplication>();
    public DbSet<StudentContactMessage> StudentContactMessages => Set<StudentContactMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<StudentProfile>(entity =>
        {
            entity.HasIndex(s => s.UserId).IsUnique();
            entity.HasIndex(s => new { s.IsProfileVisibleToCompanies, s.City });
            entity.HasOne(s => s.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<StudentProfile>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CompanyProfile>(entity =>
        {
            entity.HasIndex(c => c.UserId).IsUnique();
            entity.HasOne(c => c.User)
                .WithOne(u => u.CompanyProfile)
                .HasForeignKey<CompanyProfile>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InternshipCategory>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.Slug).IsUnique();
        });

        builder.Entity<Skill>(entity =>
        {
            entity.HasIndex(s => s.Name).IsUnique();
        });

        builder.Entity<StudentSkill>(entity =>
        {
            entity.HasKey(ss => new { ss.StudentProfileId, ss.SkillId });

            entity.HasOne(ss => ss.StudentProfile)
                .WithMany(sp => sp.StudentSkills)
                .HasForeignKey(ss => ss.StudentProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ss => ss.Skill)
                .WithMany(s => s.StudentSkills)
                .HasForeignKey(ss => ss.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InternshipSkill>(entity =>
        {
            entity.HasKey(isk => new { isk.InternshipId, isk.SkillId });

            entity.HasOne(isk => isk.Internship)
                .WithMany(i => i.InternshipSkills)
                .HasForeignKey(isk => isk.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(isk => isk.Skill)
                .WithMany(s => s.InternshipSkills)
                .HasForeignKey(isk => isk.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Internship>(entity =>
        {
            entity.HasOne(i => i.CompanyProfile)
                .WithMany(c => c.Internships)
                .HasForeignKey(i => i.CompanyProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Category)
                .WithMany(c => c.Internships)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => new { i.ApprovalStatus, i.IsActive, i.ApplicationDeadline });
            entity.HasIndex(i => i.City);
        });

        builder.Entity<InternshipApplication>(entity =>
        {
            // Prevent duplicate applications from the same student to the same internship.
            entity.HasIndex(a => new { a.InternshipId, a.StudentProfileId }).IsUnique();

            entity.HasOne(a => a.Internship)
                .WithMany(i => i.Applications)
                .HasForeignKey(a => a.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict delete from StudentProfile to avoid SQL Server multiple cascade paths.
            entity.HasOne(a => a.StudentProfile)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<StudentContactMessage>(entity =>
        {
            entity.HasIndex(m => new { m.StudentProfileId, m.SentAt });
            entity.HasIndex(m => new { m.CompanyProfileId, m.SentAt });
            entity.HasIndex(m => new { m.StudentProfileId, m.Status });

            entity.HasOne(m => m.CompanyProfile)
                .WithMany(c => c.SentContactMessages)
                .HasForeignKey(m => m.CompanyProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict delete from StudentProfile to avoid SQL Server multiple cascade paths.
            entity.HasOne(m => m.StudentProfile)
                .WithMany(s => s.ReceivedContactMessages)
                .HasForeignKey(m => m.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
