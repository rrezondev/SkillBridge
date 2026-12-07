using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SkillBridge.Helpers;
using SkillBridge.Models;

namespace SkillBridge.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, bool isDevelopment)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Apply any pending migrations automatically at startup in development,
        // or ensure schema is up-to-date when database is reachable.
        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager);
        await SeedCategoriesAsync(context);
        await SeedSkillsAsync(context);

        if (isDevelopment)
        {
            var adminPassword = Environment.GetEnvironmentVariable("SKILLBRIDGE_SEED_ADMIN_PASSWORD");
            var companyPassword = Environment.GetEnvironmentVariable("SKILLBRIDGE_SEED_COMPANY_PASSWORD");
            var studentPassword = Environment.GetEnvironmentVariable("SKILLBRIDGE_SEED_STUDENT_PASSWORD");

            if (string.IsNullOrWhiteSpace(adminPassword) ||
                string.IsNullOrWhiteSpace(companyPassword) ||
                string.IsNullOrWhiteSpace(studentPassword))
            {
                var logger = serviceProvider
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger(nameof(DbInitializer));
                logger.LogInformation(
                    "Development sample data was not seeded. Set {AdminVariable}, {CompanyVariable}, and {StudentVariable} to enable it.",
                    "SKILLBRIDGE_SEED_ADMIN_PASSWORD",
                    "SKILLBRIDGE_SEED_COMPANY_PASSWORD",
                    "SKILLBRIDGE_SEED_STUDENT_PASSWORD");
                return;
            }

            await SeedDevelopmentDataAsync(
                context,
                userManager,
                adminPassword,
                companyPassword,
                studentPassword);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = [AppRoles.Admin, AppRoles.Company, AppRoles.Student];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.InternshipCategories.AnyAsync())
        {
            return;
        }

        var categories = new List<InternshipCategory>
        {
            new()
            {
                Name = "Zhvillim Softueri & IT",
                Slug = "zhvillim-softueri-it",
                Description = "Programim web, mobile, testimi i softuerit dhe arkitektura cloud.",
                IconClass = "bi-code-slash",
                IsActive = true
            },
            new()
            {
                Name = "Financa & Kontabilitet",
                Slug = "financa-kontabilitet",
                Description = "Kontabilitet, auditim, analiza financiare dhe shërbime bankare.",
                IconClass = "bi-cash-coin",
                IsActive = true
            },
            new()
            {
                Name = "Marketing Digjital & Media",
                Slug = "marketing-digjital-media",
                Description = "Menaxhim i rrjeteve sociale, SEO, përmbajtje dhe fushata digjitale.",
                IconClass = "bi-megaphone",
                IsActive = true
            },
            new()
            {
                Name = "Dizajn UI/UX & Grafik",
                Slug = "dizajn-ui-ux-grafik",
                Description = "Dizajnim i ndërfaqeve, prototipizim dhe identitet vizual.",
                IconClass = "bi-palette",
                IsActive = true
            },
            new()
            {
                Name = "Rrjeta & Telekomunikacion",
                Slug = "rrjeta-telekomunikacion",
                Description = "Administrim sistemesh, siguri kibernetike dhe infrastrukturë rrjeti.",
                IconClass = "bi-hdd-network",
                IsActive = true
            },
            new()
            {
                Name = "Inxhinieri & Energji",
                Slug = "inxhinieri-energji",
                Description = "Inxhinieri elektrike, mekanike, energji e ripërtëritshme dhe CAD.",
                IconClass = "bi-lightning-charge",
                IsActive = true
            },
            new()
            {
                Name = "Burime Njerëzore & Administratë",
                Slug = "burime-njerezore-administrate",
                Description = "Rekrutim, menaxhim zyre, koordinim projektesh dhe administrim.",
                IconClass = "bi-people",
                IsActive = true
            },
            new()
            {
                Name = "Juridik & Konsulencë",
                Slug = "juridik-konsulence",
                Description = "Asistencë ligjore, hulumtim juridik dhe pajtueshmëri korporative.",
                IconClass = "bi-bank",
                IsActive = true
            }
        };

        context.InternshipCategories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSkillsAsync(ApplicationDbContext context)
    {
        if (await context.Skills.AnyAsync())
        {
            return;
        }

        string[] skillNames =
        [
            "C#", "ASP.NET Core", "SQL Server", "Entity Framework Core",
            "HTML5 & CSS3", "Bootstrap 5", "JavaScript", "TypeScript",
            "Python", "Java", "Git & GitHub", "UI/UX Design",
            "Figma", "Adobe Photoshop", "Marketing Digjital", "SEO",
            "Microsoft Excel", "Analizë Financiare", "Kontabilitet",
            "Rrjeta Kompjuterike", "Linux", "AutoCAD", "Komunikim Profesional",
            "Gjuhë Angleze"
        ];

        var skills = skillNames.Select(n => new Skill { Name = n }).ToList();
        context.Skills.AddRange(skills);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDevelopmentDataAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        string adminPassword,
        string companyPassword,
        string studentPassword)
    {
        // Seed Administrator (Development test account)
        await EnsureUserAsync(
            userManager,
            "admin@skillbridge.ks",
            adminPassword,
            "Arben",
            "Krasniqi",
            AppRoles.Admin);

        // If companies already exist, do not overwrite or duplicate existing user data.
        if (await context.CompanyProfiles.AnyAsync() || await context.StudentProfiles.AnyAsync())
        {
            return;
        }

        // Seed 5 Sample Companies
        var companyDefinitions = new[]
        {
            new
            {
                Email = "kompania@skillbridge.ks",
                FirstName = "Besnik",
                LastName = "Gashi",
                CompanyName = "KosovaTech Solutions",
                City = "Prishtinë",
                Industry = "Teknologji Informative & Softuer",
                Website = "https://kosovatech.example.com",
                ContactEmail = "karriera@kosovatech.example.com",
                LogoPath = "/images/companies/kosovatech.svg",
                Description = "Kompani lidere në Prishtinë e fokusuar në zhvillimin e sistemeve enterprise me .NET, cloud dhe inteligjencë artificiale për tregun vendor dhe evropian."
            },
            new
            {
                Email = "financa@dardaniafin.ks",
                FirstName = "Valbona",
                LastName = "Berisha",
                CompanyName = "Dardania Financa & Audit",
                City = "Prishtinë",
                Industry = "Financa & Banka",
                Website = "https://dardaniafin.example.com",
                ContactEmail = "hr@dardaniafin.example.com",
                LogoPath = "/images/companies/dardania-fin.svg",
                Description = "Firmë konsulence financiare dhe auditimi që mbështet bizneset e vogla dhe të mesme në Kosovë me raportim financiar dhe planifikim tatimor."
            },
            new
            {
                Email = "info@pixelprizren.ks",
                FirstName = "Driton",
                LastName = "Hoxha",
                CompanyName = "Pixel Prizren Studio",
                City = "Prizren",
                Industry = "Marketing & Media Digjitale",
                Website = "https://pixelprizren.example.com",
                ContactEmail = "jobs@pixelprizren.example.com",
                LogoPath = "/images/companies/pixel-prizren.svg",
                Description = "Agjenci kreative në Prizren e specializuar në dizajn UI/UX, brendim, marketing digjital dhe prodhim të përmbajtjes vizuale."
            },
            new
            {
                Email = "hr@albanet.ks",
                FirstName = "Flamur",
                LastName = "Rexhepi",
                CompanyName = "AlbaNet Telekom",
                City = "Ferizaj",
                Industry = "Telekomunikacion",
                Website = "https://albanet.example.com",
                ContactEmail = "praktika@albanet.example.com",
                LogoPath = "/images/companies/alba-net.svg",
                Description = "Ofrues i shërbimeve të internetit me fibër optike, rrjeteve korporative dhe sigurisë kibernetike në regjionin e Ferizajt dhe më gjerë."
            },
            new
            {
                Email = "karriera@greenkosova.ks",
                FirstName = "Erza",
                LastName = "Shala",
                CompanyName = "GreenEnergy Kosova",
                City = "Pejë",
                Industry = "Energji & Industri",
                Website = "https://greenenergy.example.com",
                ContactEmail = "info@greenenergy.example.com",
                LogoPath = "/images/companies/green-energy.svg",
                Description = "Kompani inxhinierike e dedikuar në projektimin e sistemeve solare, efiçiencës energjetike dhe infrastrukturës së gjelbër."
            }
        };

        var companies = new List<CompanyProfile>();
        foreach (var c in companyDefinitions)
        {
            var user = await EnsureUserAsync(userManager, c.Email, companyPassword, c.FirstName, c.LastName, AppRoles.Company);
            var profile = new CompanyProfile
            {
                UserId = user.Id,
                CompanyName = c.CompanyName,
                Description = c.Description,
                Industry = c.Industry,
                City = c.City,
                Website = c.Website,
                ContactEmail = c.ContactEmail,
                LogoPath = c.LogoPath
            };
            context.CompanyProfiles.Add(profile);
            companies.Add(profile);
        }
        await context.SaveChangesAsync();

        // Seed 3 Sample Students
        var studentDefinitions = new[]
        {
            new
            {
                Email = "studenti@skillbridge.ks",
                FirstName = "Liridon",
                LastName = "Kelmendi",
                Phone = "+383 44 123 456",
                City = "Prishtinë",
                University = "Universiteti i Prishtinës \"Hasan Prishtina\"",
                StudyProgram = "Shkenca Kompjuterike dhe Inxhinieri",
                AcademicYear = "Viti III (Bachelor)",
                Bio = "Student i vitit të tretë me pasion për zhvillimin backend në ASP.NET Core, baza të dhënash relacionale dhe arkitekturën e sistemeve web.",
                Skills = new[] { "C#", "ASP.NET Core", "SQL Server", "Entity Framework Core", "HTML5 & CSS3", "Bootstrap 5", "Git & GitHub" }
            },
            new
            {
                Email = "elena.morina@student.ks",
                FirstName = "Elena",
                LastName = "Morina",
                Phone = "+383 49 234 567",
                City = "Prizren",
                University = "Universiteti për Biznes dhe Teknologji (UBT)",
                StudyProgram = "Dizajn Grafik dhe Multimedia",
                AcademicYear = "Viti III (Bachelor)",
                Bio = "E fokusuar në dizajnimin e ndërfaqeve moderne UI/UX dhe përvojës së përdoruesit me Figma dhe vegla kreative.",
                Skills = new[] { "UI/UX Design", "Figma", "Adobe Photoshop", "HTML5 & CSS3", "Marketing Digjital", "Gjuhë Angleze" }
            },
            new
            {
                Email = "gent.ahmeti@student.ks",
                FirstName = "Gent",
                LastName = "Ahmeti",
                Phone = "+383 45 345 678",
                City = "Ferizaj",
                University = "Kolegji Riinvest",
                StudyProgram = "Ekonomi dhe Financa",
                AcademicYear = "Viti IV (Bachelor)",
                Bio = "Student i financave i interesuar për analizë të të dhënave financiare, kontabilitet digjital dhe raportim korporativ.",
                Skills = new[] { "Microsoft Excel", "Analizë Financiare", "Kontabilitet", "Komunikim Profesional", "Gjuhë Angleze" }
            }
        };

        var allSkills = await context.Skills.ToDictionaryAsync(s => s.Name, StringComparer.OrdinalIgnoreCase);
        var students = new List<StudentProfile>();

        foreach (var s in studentDefinitions)
        {
            var user = await EnsureUserAsync(userManager, s.Email, studentPassword, s.FirstName, s.LastName, AppRoles.Student);
            var profile = new StudentProfile
            {
                UserId = user.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                PhoneNumber = s.Phone,
                City = s.City,
                University = s.University,
                StudyProgram = s.StudyProgram,
                AcademicYear = s.AcademicYear,
                Bio = s.Bio
            };

            foreach (var skillName in s.Skills)
            {
                if (allSkills.TryGetValue(skillName, out var skill))
                {
                    profile.StudentSkills.Add(new StudentSkill
                    {
                        SkillId = skill.Id,
                        ProficiencyLevel = "Mesatar"
                    });
                }
            }

            context.StudentProfiles.Add(profile);
            students.Add(profile);
        }
        await context.SaveChangesAsync();

        var categories = await context.InternshipCategories.ToDictionaryAsync(c => c.Slug);
        var today = DateTime.UtcNow.Date;

        // Seed 12 Sample Internships (10 Approved + 2 Pending for Admin moderation)
        var internshipSpecs = new[]
        {
            new
            {
                Company = companies[0],
                Category = categories["zhvillim-softueri-it"],
                Title = "Praktikant për Zhvillim Web (.NET / ASP.NET Core)",
                City = "Prishtinë",
                Arrangement = WorkArrangement.Hybrid,
                Duration = 3,
                IsPaid = true,
                Stipend = (decimal?)350m,
                Positions = 2,
                Deadline = today.AddDays(25),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Bashkohu me ekipin tonë inxhinierik në Prishtinë për të punuar në aplikacione reale me ASP.NET Core MVC, Entity Framework Core dhe SQL Server.",
                Responsibilities = "- Zhvillimi i moduleve të reja në C# dhe ASP.NET Core MVC\n- Shkrimi i pyetjeve të optimizuara në SQL Server\n- Pjesëmarrje në code reviews dhe takime javore agile\n- Dokumentimi teknik i funksionaliteteve",
                Requirements = "- Student i vitit të III ose i diplomuar në Shkenca Kompjuterike\n- Njohuri bazë në C#, OOP dhe baza të dhënash SQL\n- Njohuri të HTML5, CSS3 dhe Bootstrap\n- Vullnet i lartë për të mësuar në ekip",
                Skills = new[] { "C#", "ASP.NET Core", "SQL Server", "Entity Framework Core", "Git & GitHub" }
            },
            new
            {
                Company = companies[0],
                Category = categories["zhvillim-softueri-it"],
                Title = "Praktikant Frontend (HTML5, CSS3, JavaScript)",
                City = "Prishtinë",
                Arrangement = WorkArrangement.Remote,
                Duration = 3,
                IsPaid = true,
                Stipend = (decimal?)300m,
                Positions = 2,
                Deadline = today.AddDays(18),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Mundësi praktike online për studentë që duan të zhvillojnë ndërfaqe moderne dhe responsive për platformat tona web.",
                Responsibilities = "- Ndërtimi i komponentëve UI të pastër dhe responsive me Bootstrap 5\n- Integrimi me backend API dhe validimet në JavaScript\n- Testimi i përshtatshmërisë në pajisje mobile",
                Requirements = "- Njohuri të mira të HTML5, CSS3 dhe JavaScript\n- Njohuri bazë në Bootstrap 5 dhe Git\n- Vëmendje ndaj detajeve vizuale",
                Skills = new[] { "HTML5 & CSS3", "Bootstrap 5", "JavaScript", "Git & GitHub" }
            },
            new
            {
                Company = companies[0],
                Category = categories["zhvillim-softueri-it"],
                Title = "Praktikant për Testim të Softuerit (QA)",
                City = "Prishtinë",
                Arrangement = WorkArrangement.OnSite,
                Duration = 4,
                IsPaid = true,
                Stipend = (decimal?)280m,
                Positions = 1,
                Deadline = today.AddDays(30),
                Approval = ApprovalStatus.Approved,
                Featured = false,
                Description = "Mëso metodologjitë profesionale të testimit manual dhe të automatizuar në projekte reale softuerike.",
                Responsibilities = "- Hartimi i rasteve të testimit (test cases)\n- Raportimi i defekteve dhe verifikimi i zgjidhjeve\n- Bashkëpunimi me zhvilluesit për cilësinë e kodit",
                Requirements = "- Njohuri bazë të ciklit të zhvillimit të softuerit\n- Aftësi analitike dhe komunikim i qartë\n- Njohje e gjuhës angleze",
                Skills = new[] { "SQL Server", "Git & GitHub", "Gjuhë Angleze" }
            },
            new
            {
                Company = companies[1],
                Category = categories["financa-kontabilitet"],
                Title = "Praktikant në Kontabilitet dhe Raportim Financiar",
                City = "Prishtinë",
                Arrangement = WorkArrangement.OnSite,
                Duration = 6,
                IsPaid = true,
                Stipend = (decimal?)320m,
                Positions = 2,
                Deadline = today.AddDays(22),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Praktikë e strukturuar gjashtëmujore ku studentët e ekonomisë fitojnë përvojë direkte në kontabilitetin e bizneseve kosovare.",
                Responsibilities = "- Regjistrimi i faturave dhe transaksioneve ditore\n- Përgatitja e pasqyrave mujore në Excel\n- Asistencë në përgatitjen e deklaratave tatimore",
                Requirements = "- Student i vitit të III/IV ose i diplomuar në Ekonomi/Financa\n- Njohuri të avancuara në Microsoft Excel\n- Saktësi dhe etikë e lartë profesionale",
                Skills = new[] { "Microsoft Excel", "Kontabilitet", "Analizë Financiare" }
            },
            new
            {
                Company = companies[1],
                Category = categories["financa-kontabilitet"],
                Title = "Asistent Praktikant i Auditimit të Brendshëm",
                City = "Prishtinë",
                Arrangement = WorkArrangement.Hybrid,
                Duration = 4,
                IsPaid = true,
                Stipend = (decimal?)300m,
                Positions = 1,
                Deadline = today.AddDays(12),
                Approval = ApprovalStatus.Approved,
                Featured = false,
                Description = "Mbështet ekipin e auditimit në analizën e riskut financiar dhe kontrollin e dokumentacionit të klientëve.",
                Responsibilities = "- Verifikimi i dokumentacionit financiar\n- Analiza e treguesve kryesorë financiarë\n- Përgatitja e raporteve përmbledhëse",
                Requirements = "- Studime në Financa, Banka ose Kontabilitet\n- Aftësi të shkëlqyera analitike\n- Njohuri të mira të gjuhës angleze",
                Skills = new[] { "Analizë Financiare", "Microsoft Excel", "Gjuhë Angleze" }
            },
            new
            {
                Company = companies[2],
                Category = categories["dizajn-ui-ux-grafik"],
                Title = "Praktikant UI/UX Dizajn",
                City = "Prizren",
                Arrangement = WorkArrangement.Hybrid,
                Duration = 3,
                IsPaid = true,
                Stipend = (decimal?)250m,
                Positions = 2,
                Deadline = today.AddDays(20),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Krijo prototipa dhe dizajne të pastra për ueb-aplikacione dhe aplikacione mobile në studion tonë në Prizren.",
                Responsibilities = "- Krijimi i wireframes dhe prototipave në Figma\n- Përgatitja e komponentëve UI konsistentë\n- Pjesëmarrje në sesione me klientë dhe dizajnerë seniorë",
                Requirements = "- Njohuri bazë në Figma dhe parimet e UI/UX\n- Portofolio fillestare ose punime studentore\n- Kreativitet dhe komunikim i mirë",
                Skills = new[] { "UI/UX Design", "Figma", "Adobe Photoshop" }
            },
            new
            {
                Company = companies[2],
                Category = categories["marketing-digjital-media"],
                Title = "Praktikant për Marketing Digjital dhe SEO",
                City = "Prizren",
                Arrangement = WorkArrangement.Remote,
                Duration = 3,
                IsPaid = true,
                Stipend = (decimal?)220m,
                Positions = 2,
                Deadline = today.AddDays(14),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Mëso si planifikohen dhe optimizohen fushatat e marketingut digjital dhe strategjitë SEO për brende vendore.",
                Responsibilities = "- Menaxhimi i kalendarit të përmbajtjes në rrjete sociale\n- Hulumtimi i fjalëve kyçe dhe optimizimi SEO\n- Analizimi i performancës së fushatave",
                Requirements = "- Interesim i lartë për marketingun digjital\n- Shkrim i saktë në gjuhën shqipe dhe angleze\n- Kreativitet në krijimin e përmbajtjes",
                Skills = new[] { "Marketing Digjital", "SEO", "Komunikim Profesional", "Gjuhë Angleze" }
            },
            new
            {
                Company = companies[3],
                Category = categories["rrjeta-telekomunikacion"],
                Title = "Praktikant Administrator Rrjeti dhe Sistemesh",
                City = "Ferizaj",
                Arrangement = WorkArrangement.OnSite,
                Duration = 6,
                IsPaid = true,
                Stipend = (decimal?)350m,
                Positions = 2,
                Deadline = today.AddDays(28),
                Approval = ApprovalStatus.Approved,
                Featured = true,
                Description = "Mundësi praktike me mentorim të drejtpërdrejtë në infrastrukturë të rrjeteve, serverë Linux dhe konfigurim të pajisjeve.",
                Responsibilities = "- Monitorimi i rrjetit dhe zgjidhja e problemeve bazë\n- Konfigurimi i ruterëve dhe switch-ave në laborator\n- Mbështetje në administrimin e serverëve Linux",
                Requirements = "- Student i Shkencave Kompjuterike ose Telekomunikacionit\n- Njohuri bazë për TCP/IP dhe sistemet Linux\n- Gatishmëri për punë në terren dhe zyrë",
                Skills = new[] { "Rrjeta Kompjuterike", "Linux", "Komunikim Profesional" }
            },
            new
            {
                Company = companies[3],
                Category = categories["burime-njerezore-administrate"],
                Title = "Praktikant në Burime Njerëzore dhe Koordinim",
                City = "Ferizaj",
                Arrangement = WorkArrangement.OnSite,
                Duration = 3,
                IsPaid = false,
                Stipend = (decimal?)null,
                Positions = 1,
                Deadline = today.AddDays(10),
                Approval = ApprovalStatus.Approved,
                Featured = false,
                Description = "Përvojë praktike në proceset e rekrutimit, organizimin e intervistave dhe administrimin e dokumentacionit të stafit.",
                Responsibilities = "- Koordinimi i orareve të intervistave\n- Përditësimi i databazës së kandidatëve\n- Mbështetje administrative për ekipin e HR",
                Requirements = "- Aftësi të larta organizative dhe komunikuese\n- Njohuri të pakos Microsoft Office\n- Diskrecion dhe profesionalizëm",
                Skills = new[] { "Komunikim Profesional", "Microsoft Excel" }
            },
            new
            {
                Company = companies[4],
                Category = categories["inxhinieri-energji"],
                Title = "Praktikant Inxhinier i Sistemeve Solare (AutoCAD)",
                City = "Pejë",
                Arrangement = WorkArrangement.OnSite,
                Duration = 4,
                IsPaid = true,
                Stipend = (decimal?)320m,
                Positions = 2,
                Deadline = today.AddDays(27),
                Approval = ApprovalStatus.Approved,
                Featured = false,
                Description = "Merr pjesë në projektimin teknik të sistemeve fotovoltaike dhe analizën e efiçiencës energjetike në regjionin e Pejës.",
                Responsibilities = "- Përgatitja e skicave teknike në AutoCAD\n- Llogaritja e kapacitetit të sistemeve solare\n- Vizita teknike me ekipin inxhinierik",
                Requirements = "- Student i Inxhinierisë Elektrike ose Mekanike\n- Njohuri bazë në AutoCAD\n- Njohuri të përgjithshme për energjinë elektrike",
                Skills = new[] { "AutoCAD", "Microsoft Excel", "Gjuhë Angleze" }
            },
            // 2 Pending internships for Admin moderation queue
            new
            {
                Company = companies[4],
                Category = categories["inxhinieri-energji"],
                Title = "Praktikant për Analizë të Efiçiencës Energjetike",
                City = "Gjakovë",
                Arrangement = WorkArrangement.Hybrid,
                Duration = 3,
                IsPaid = true,
                Stipend = (decimal?)280m,
                Positions = 1,
                Deadline = today.AddDays(35),
                Approval = ApprovalStatus.Pending,
                Featured = false,
                Description = "Praktikë e re e fokusuar në auditimin energjetik të objekteve publike dhe industriale në rajonin e Dukagjinit.",
                Responsibilities = "- Mbledhja dhe strukturimi i të dhënave të konsumit\n- Përgatitja e raporteve fillestare teknike",
                Requirements = "- Student i Inxhinierisë\n- Njohuri të mira në Excel",
                Skills = new[] { "Microsoft Excel", "AutoCAD" }
            },
            new
            {
                Company = companies[2],
                Category = categories["zhvillim-softueri-it"],
                Title = "Praktikant Zhvillues WordPress & E-Commerce",
                City = "Gjilan",
                Arrangement = WorkArrangement.Remote,
                Duration = 2,
                IsPaid = true,
                Stipend = (decimal?)200m,
                Positions = 1,
                Deadline = today.AddDays(24),
                Approval = ApprovalStatus.Pending,
                Featured = false,
                Description = "Përkrahje në ndërtimin dhe mirëmbajtjen e dyqaneve online për biznese të reja në Kosovë.",
                Responsibilities = "- Konfigurimi i faqeve dhe temave responsive\n- Përshtatja e CSS dhe testimi i shpejtësisë",
                Requirements = "- Njohuri të HTML5, CSS3 dhe koncepteve bazë web",
                Skills = new[] { "HTML5 & CSS3", "JavaScript", "SEO" }
            }
        };

        var internships = new List<Internship>();
        foreach (var spec in internshipSpecs)
        {
            var internship = new Internship
            {
                CompanyProfileId = spec.Company.Id,
                CategoryId = spec.Category.Id,
                Title = spec.Title,
                City = spec.City,
                WorkArrangement = spec.Arrangement,
                DurationMonths = spec.Duration,
                IsPaid = spec.IsPaid,
                MonthlyStipendEur = spec.Stipend,
                OpenPositions = spec.Positions,
                ApplicationDeadline = spec.Deadline,
                ApprovalStatus = spec.Approval,
                IsActive = true,
                IsFeatured = spec.Featured,
                Description = spec.Description,
                Responsibilities = spec.Responsibilities,
                Requirements = spec.Requirements
            };

            foreach (var skillName in spec.Skills)
            {
                if (allSkills.TryGetValue(skillName, out var skill))
                {
                    internship.InternshipSkills.Add(new InternshipSkill { SkillId = skill.Id });
                }
            }

            context.Internships.Add(internship);
            internships.Add(internship);
        }
        await context.SaveChangesAsync();

        // Seed Sample Applications
        var applications = new List<InternshipApplication>
        {
            new()
            {
                InternshipId = internships[0].Id,
                StudentProfileId = students[0].Id,
                MotivationMessage = "Jam student i vitit të tretë në Shkenca Kompjuterike dhe kam zhvilluar disa projekte akademike me ASP.NET Core MVC dhe SQL Server. Do të doja shumë të kontribuoj dhe të mësoj pranë ekipit të KosovaTech Solutions.",
                Status = ApplicationStatus.UnderReview,
                CompanyNotes = "Profil shumë premtues, i ftuar për intervistë teknike këtë javë.",
                AppliedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                InternshipId = internships[1].Id,
                StudentProfileId = students[0].Id,
                MotivationMessage = "Kam njohuri të mira në HTML5, CSS3 dhe Bootstrap 5 dhe dëshiroj të zgjeroj përvojën time në zhvillimin frontend përmes kësaj praktike online.",
                Status = ApplicationStatus.Submitted,
                AppliedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                InternshipId = internships[5].Id,
                StudentProfileId = students[1].Id,
                MotivationMessage = "Si studente e Dizajnit Grafik dhe Multimedia në Prizren, kam realizuar disa prototipe UI/UX në Figma dhe jam shumë e motivuar të punoj me ekipin e Pixel Prizren Studio.",
                Status = ApplicationStatus.Accepted,
                CompanyNotes = "Portofolio e shkëlqyer! E pranuar për ciklin pranveror.",
                AppliedAt = DateTime.UtcNow.AddDays(-8),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                InternshipId = internships[3].Id,
                StudentProfileId = students[2].Id,
                MotivationMessage = "Jam student i vitit të katërt në Ekonomi dhe Financa me njohuri të avancuara në Excel dhe kontabilitet bazik. Kjo praktikë përshtatet plotësisht me synimet e mia profesionale.",
                Status = ApplicationStatus.Submitted,
                AppliedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            }
        };

        context.InternshipApplications.AddRange(applications);
        await context.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string firstName,
        string lastName,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Dështoi krijimi i përdoruesit fillestar {email}: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}
