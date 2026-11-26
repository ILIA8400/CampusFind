using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Identity;

/// <summary>
/// Idempotent development seed data: roles, the admin account, sample students,
/// default categories, sample item reports, sample ownership claims and sample
/// notifications. Running the application multiple times never creates duplicates.
/// When the database still holds demo rows from an older seed version (for example
/// English sample data), the stale demo rows are replaced with the current ones.
/// </summary>
public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string StudentRole = "Student";

    /// <summary>Emails of every account created by this seeder.</summary>
    private static readonly string[] SeedEmails =
    {
        "admin@campusfind.local",
        "john@campusfind.local",
        "sarah@campusfind.local",
        "alex@campusfind.local",
        "emma@campusfind.local",
        "david@campusfind.local"
    };

    /// <summary>Titles of the sample items; used to recognize the current seed data.</summary>
    private static readonly string[] SampleItemTitles =
    {
        "کوله‌پشتی آبی جنسپورت",
        "کیف پول چرم مشکی",
        "گوشی آیفون ۱۳ با قاب آبی",
        "کارت دانشجویی",
        "کلید خودرو با ریموت تویوتا",
        "هدفون سونی WH-1000XM4",
        "کتاب حسابان (ویرایش هشتم استوارت)",
        "کاپشن پافر نورت‌فیس",
        "محفظه شارژ ایرپاد پرو",
        "عینک طبی با قاب مشکی",
        "چتر سرمه‌ای بزرگ",
        "شارژر مک‌بوک پرو",
        "قوطی آب استیل خاکستری",
        "ماشین‌حساب گرافیکی TI-84",
        "کتابخوان کیندل پیپروایت",
        "دفتر آزمایشگاه سبز",
        "ساعت مچی نقره‌ای کاسیو",
        "ست نقشه‌کشی مهندسی"
    };

    private static readonly (string Name, string Description)[] DefaultCategories =
    {
        ("الکترونیک", "گوشی، لپ‌تاپ، هدفون، شارژر و سایر تجهیزات الکترونیکی."),
        ("مدارک و کارت‌ها", "کارت دانشجویی، گواهینامه، دفاتر و مدارک شخصی."),
        ("کیف و کوله", "کوله‌پشتی، کیف دستی، چمدان و سایر کیف‌ها."),
        ("پوشاک", "کاپشن، شال، دستکش و سایر لباس‌ها."),
        ("لوازم جانبی", "کیف پول، ساعت، عینک، زیورآلات و وسایل مشابه."),
        ("کتاب و لوازم‌تحریر", "کتاب درسی، دفتر، خودکار و لوازم تحریر."),
        ("کلیدها", "کلید منزل، کلید خودرو و آویزهای کلید."),
        ("وسایل شخصی", "چتر، قوطی آب و سایر وسایل روزمره شخصی."),
        ("متفرقه", "هر چیزی که در دسته‌بندی‌های دیگر قرار نمی‌گیرد.")
    };

    public static async Task SeedAsync(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        await EnsureRolesAsync(roleManager);
        await EnsureAdminAsync(userManager);
        await EnsureStudentsAsync(userManager);

        var categories = await EnsureCategoriesAsync(db);
        await EnsureSampleItemsAsync(db, categories);
        await EnsureSampleClaimsAsync(db);
        await EnsureSampleNotificationsAsync(db);
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AdminRole, StudentRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task EnsureAdminAsync(UserManager<ApplicationUser> userManager)
    {
        const string email = "admin@campusfind.local";

        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = "مدیر سامانه",
            StudentNumber = "STAFF-0001",
            CreatedAt = DateTime.UtcNow.AddDays(-60),
            IsActive = true
        };

        var result = await userManager.CreateAsync(admin, "Admin@12345");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }

    private static async Task EnsureStudentsAsync(UserManager<ApplicationUser> userManager)
    {
        var students = new (string Email, string FullName, string StudentNumber, int DaysAgo)[]
        {
            ("john@campusfind.local", "سعید کریمی", "401111111", 55),
            ("sarah@campusfind.local", "نگار احمدی", "401111112", 54),
            ("alex@campusfind.local", "امیرحسین رضایی", "401111113", 53),
            ("emma@campusfind.local", "مریم حسینی", "401111114", 52),
            ("david@campusfind.local", "داوود نادری", "401111115", 51)
        };

        foreach (var (email, fullName, studentNumber, daysAgo) in students)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
            {
                continue;
            }

            var student = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                StudentNumber = studentNumber,
                CreatedAt = DateTime.UtcNow.AddDays(-daysAgo),
                IsActive = true
            };

            var result = await userManager.CreateAsync(student, "Student@12345");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(student, StudentRole);
            }
        }
    }

    private static async Task<Dictionary<string, ItemCategory>> EnsureCategoriesAsync(ApplicationDbContext db)
    {
        var existing = await db.Categories.ToListAsync();
        var map = existing.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var (name, description) in DefaultCategories)
        {
            if (!map.ContainsKey(name))
            {
                var category = new ItemCategory
                {
                    Name = name,
                    Description = description,
                    CreatedAt = DateTime.UtcNow.AddDays(-50)
                };
                db.Categories.Add(category);
                map[name] = category;
            }
        }

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync();
        }

        return map;
    }

    private static async Task EnsureSampleItemsAsync(ApplicationDbContext db, Dictionary<string, ItemCategory> categories)
    {
        var existingTitles = (await db.Items
                .AsNoTracking()
                .Select(i => i.Title)
                .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (existingTitles.Count > 0)
        {
            var knownTitles = SampleItemTitles.Count(title => existingTitles.Contains(title));

            if (knownTitles == SampleItemTitles.Length)
            {
                return; // The current sample data is already present.
            }

            if (knownTitles == 0 && await db.Items.AllAsync(i => SeedEmails.Contains(i.User!.Email!)))
            {
                // The database still contains demo rows from an older seed version (for example
                // the English sample items). Replace them so the demo data matches the app.
                await RemoveDemoDataAsync(db);
                existingTitles.Clear();
            }
            else
            {
                // Real or partially migrated data: never touch existing rows.
                return;
            }
        }

        var users = await db.Users
            .AsNoTracking()
            .Where(u => u.Email!.EndsWith("@campusfind.local") && u.StudentNumber != "STAFF-0001")
            .ToListAsync();

        var byEmail = users.ToDictionary(u => u.Email!, StringComparer.OrdinalIgnoreCase);
        if (byEmail.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;

        var items = new List<LostFoundItem>
        {
            new()
            {
                Title = "کوله‌پشتی آبی جنسپورت",
                Description = "کوله‌پشتی آبی سرمه‌ای متوسط با آویز کلید کوچکی روی زیپ. داخل آن جزوه‌های درس مهندسی کامپیوتر است. هنگام مطالعه در طبقه دوم از نظرم دور شده است.",
                CategoryId = categories["کیف و کوله"].Id,
                Type = ItemType.Lost,
                Location = "کتابخانه مرکزی",
                EventDate = now.Date.AddDays(-2),
                ImagePath = "/uploads/items/seed-backpack.svg",
                Status = ItemStatus.Pending,
                UserId = byEmail["john@campusfind.local"].Id,
                CreatedAt = now.AddDays(-2).AddHours(-3)
            },
            new()
            {
                Title = "کیف پول چرم مشکی",
                Description = "کنار سینی برگرداندن سینی غذا یک کیف پول چرم دولایه مشکی پیدا کردم. چند کارت و مقداری پول نقد داخل آن است. هنوز به کسی تحویل نداده‌ام؛ برای دریافت آن با مدیریت تماس بگیرید.",
                CategoryId = categories["لوازم جانبی"].Id,
                Type = ItemType.Found,
                Location = "سلف دانشگاه",
                EventDate = now.Date.AddDays(-1),
                ImagePath = "/uploads/items/seed-wallet.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["sarah@campusfind.local"].Id,
                CreatedAt = now.AddDays(-1).AddHours(-5)
            },
            new()
            {
                Title = "گوشی آیفون ۱۳ با قاب آبی",
                Description = "گوشی آیفون ۱۳ من با قاب سیلیکونی آبی متمایز گم شده است. روی محافظ صفحه در گوشه بالا-چپ ترک کوچکی دارد. فوق‌العاده مهم است؛ همه عکس‌های درسی‌ام روی آن است.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Lost,
                Location = "دانشکده مهندسی کامپیوتر",
                EventDate = now.Date.AddDays(-3),
                ImagePath = "/uploads/items/seed-phone.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["david@campusfind.local"].Id,
                CreatedAt = now.AddDays(-3).AddHours(-2)
            },
            new()
            {
                Title = "کارت دانشجویی",
                Description = "روی یکی از میزها کارت دانشجویی پیدا کردم. نام روی کارت به‌خاطر استیکری که بخشی از آن را پوشانده قابل خواندن نبود. کارت نزد مدیریت نگهداری می‌شود.",
                CategoryId = categories["مدارک و کارت‌ها"].Id,
                Type = ItemType.Found,
                Location = "مرکز دانشجویی",
                EventDate = now.Date.AddDays(-1),
                ImagePath = "/uploads/items/seed-idcard.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["alex@campusfind.local"].Id,
                CreatedAt = now.AddDays(-1).AddHours(-8)
            },
            new()
            {
                Title = "کلید خودرو با ریموت تویوتا",
                Description = "مجموعه‌ای از کلیدهای خودرو روی حلقه فلزی با ریموت تویوتا و آویز چوبی کوچک به شکل روباه. آن‌ها را روی زمین نزدیک دروازه ورودی پیدا کردم.",
                CategoryId = categories["کلیدها"].Id,
                Type = ItemType.Found,
                Location = "پارکینگ شماره ۲",
                EventDate = now.Date.AddDays(-2),
                ImagePath = "/uploads/items/seed-keys.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["emma@campusfind.local"].Id,
                CreatedAt = now.AddDays(-2).AddHours(-1)
            },
            new()
            {
                Title = "هدفون سونی WH-1000XM4",
                Description = "هدفون بی‌سیم گوش‌پوش مشکی داخل کیف نیمه‌سختی. روی روپوش گوشی راست خط‌وخش کوچکی دارد. روی مبل‌های بخش لانج رهایمش کردم.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Lost,
                Location = "مرکز دانشجویی",
                EventDate = now.Date.AddDays(-4),
                ImagePath = "/uploads/items/seed-headphones.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["john@campusfind.local"].Id,
                CreatedAt = now.AddDays(-4).AddHours(-6)
            },
            new()
            {
                Title = "کتاب حسابان (ویرایش هشتم استوارت)",
                Description = "روی میز مطالعه یک کتاب حسابان جلدسخت پیدا کردم. نام مالک روی صفحه اول با جوهر آبی نوشته شده و در فصل ۴ برگه‌های یادداشت زردرنگ دارد.",
                CategoryId = categories["کتاب و لوازم‌تحریر"].Id,
                Type = ItemType.Found,
                Location = "کتابخانه مرکزی",
                EventDate = now.Date.AddDays(-6),
                ImagePath = "/uploads/items/seed-textbook.svg",
                Status = ItemStatus.Claimed,
                UserId = byEmail["david@campusfind.local"].Id,
                CreatedAt = now.AddDays(-6).AddHours(-4),
                UpdatedAt = now.AddDays(-3)
            },
            new()
            {
                Title = "کاپشن پافر نورت‌فیس",
                Description = "کاپشن پافر مشکی نورت‌فیس سایز M گم شده که روی جیب آستین چپش بند اسکی به رنگ قرمز بسته شده. فکر می‌کنم بعد از جلسه آزمایشگاه روی صندلی جا گذاشته‌ام.",
                CategoryId = categories["پوشاک"].Id,
                Type = ItemType.Lost,
                Location = "ساختمان دانشکده فنی",
                EventDate = now.Date.AddDays(-5),
                ImagePath = "/uploads/items/seed-jacket.svg",
                Status = ItemStatus.Rejected,
                UserId = byEmail["sarah@campusfind.local"].Id,
                CreatedAt = now.AddDays(-5).AddHours(-2)
            },
            new()
            {
                Title = "محفظه شارژ ایرپاد پرو",
                Description = "محفظه سفید شارژ ایرپاد پرو زیر یک نیمکت پیدا شد. پشت آن استیکرهای ریز دارد. امکان تست جفت‌شدن نداشتم، اما صدا که می‌دهد انگار ایرپادها داخلش هستند.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Found,
                Location = "سلف دانشگاه",
                EventDate = now.Date.AddDays(-2),
                ImagePath = "/uploads/items/seed-airpods.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["alex@campusfind.local"].Id,
                CreatedAt = now.AddDays(-2).AddHours(-7)
            },
            new()
            {
                Title = "عینک طبی با قاب مشکی",
                Description = "عینک طبی گرد با قاب مشکی داخل کیف سخت سیاه. بدون آن به‌سختی می‌توانم از روی تخته کلاس یادداشت بردارم؛ پس هر کمکی واقعاً سپاسگزارانه است.",
                CategoryId = categories["لوازم جانبی"].Id,
                Type = ItemType.Lost,
                Location = "کتابخانه مرکزی",
                EventDate = now.Date.AddDays(-7),
                ImagePath = "/uploads/items/seed-glasses.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["emma@campusfind.local"].Id,
                CreatedAt = now.AddDays(-7).AddHours(-3)
            },
            new()
            {
                Title = "چتر سرمه‌ای بزرگ",
                Description = "چتر بزرگ سرمه‌ای با دسته چوبی که به ایستگاه اتوبوس تکیه داده شده بود. کاملاً خشک بود؛ پس احتمالاً تازه همان‌جا جا گذاشته شده بود.",
                CategoryId = categories["وسایل شخصی"].Id,
                Type = ItemType.Found,
                Location = "ایستگاه اتوبوس",
                EventDate = now.Date.AddDays(-3),
                ImagePath = "/uploads/items/seed-umbrella.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["sarah@campusfind.local"].Id,
                CreatedAt = now.AddDays(-3).AddHours(-9)
            },
            new()
            {
                Title = "شارژر مک‌بوک پرو",
                Description = "شارژر ۶۷ واتی مک‌بوک پرو من (آجر سفید با کابل USB-C) گم شده. دور کابلش نوار چسب برقی آبی پیچیده شده. داخل پریز میز کلاس جا گذاشته‌ام.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Lost,
                Location = "دانشکده مهندسی کامپیوتر",
                EventDate = now.Date.AddDays(-1),
                ImagePath = "/uploads/items/seed-charger.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["john@campusfind.local"].Id,
                CreatedAt = now.AddDays(-1).AddHours(-2)
            },
            new()
            {
                Title = "قوطی آب استیل خاکستری",
                Description = "قوطی آب دوجداره‌ای استیل با رنگ خاکستری مات و قلاب کارابین روی درِ آن. بعد از مسابقه بسکتبال آن را بین صندلی‌های سکو پیدا کردم.",
                CategoryId = categories["وسایل شخصی"].Id,
                Type = ItemType.Found,
                Location = "سالن ورزشی",
                EventDate = now.Date.AddDays(-4),
                ImagePath = "/uploads/items/seed-bottle.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["david@campusfind.local"].Id,
                CreatedAt = now.AddDays(-4).AddHours(-5)
            },
            new()
            {
                Title = "ماشین‌حساب گرافیکی TI-84",
                Description = "ماشین‌حساب گرافیکی TI-84 Plus CE من گم شده. سرمه‌ای تیره است و حروف اول اسمم به‌صورت خیلی کم‌رنگ روی پشت آن خراشیده شده. هفته بعد برای آزمون آمار به آن نیاز دارم.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Lost,
                Location = "ساختمان دانشکده فنی",
                EventDate = now.Date.AddDays(-2),
                ImagePath = "/uploads/items/seed-calculator.svg",
                Status = ItemStatus.Pending,
                UserId = byEmail["alex@campusfind.local"].Id,
                CreatedAt = now.AddDays(-2).AddHours(-4)
            },
            new()
            {
                Title = "کتابخوان کیندل پیپروایت",
                Description = "یک کیندل پیپروایت (نسل دهم) با روکش پارچه‌ای تیره پیدا کردم. دستگاه با رمز قفل است. داخل یکی از اتاقک‌های کتابخانه در حال شارژ بود.",
                CategoryId = categories["الکترونیک"].Id,
                Type = ItemType.Found,
                Location = "کتابخانه مرکزی",
                EventDate = now.Date.AddDays(-8),
                ImagePath = "/uploads/items/seed-kindle.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["emma@campusfind.local"].Id,
                CreatedAt = now.AddDays(-8).AddHours(-1)
            },
            new()
            {
                Title = "دفتر آزمایشگاه سبز",
                Description = "دفتر آزمایشگاه جلدسخت سبز، سایز A4 با صفحات شطرنجی. نامم و شماره گروه آزمایشگاهم روی صفحه اول نوشته شده. گزارش‌های کامل یک نیم‌سال آزمایشگاه شیمی داخل آن است.",
                CategoryId = categories["کتاب و لوازم‌تحریر"].Id,
                Type = ItemType.Lost,
                Location = "آزمایشگاه علوم",
                EventDate = now.Date.AddDays(-5),
                ImagePath = "/uploads/items/seed-notebook.svg",
                Status = ItemStatus.Published,
                UserId = byEmail["david@campusfind.local"].Id,
                CreatedAt = now.AddDays(-5).AddHours(-8)
            },
            new()
            {
                Title = "ساعت مچی نقره‌ای کاسیو",
                Description = "ساعت مچی کلاسیک کاسیو با بند فلزی نقره‌ای و صفحه آبی کوچک. روی پیاده‌رو نزدیک ورودی پیدا کردم. نزدیک میز مدیریت در امانت نگه داشته شده است.",
                CategoryId = categories["لوازم جانبی"].Id,
                Type = ItemType.Found,
                Location = "پارکینگ شماره ۱",
                EventDate = now.Date.AddDays(-10),
                ImagePath = "/uploads/items/seed-watch.svg",
                Status = ItemStatus.Returned,
                UserId = byEmail["sarah@campusfind.local"].Id,
                CreatedAt = now.AddDays(-10).AddHours(-2),
                UpdatedAt = now.AddDays(-4)
            },
            new()
            {
                Title = "ست نقشه‌کشی مهندسی",
                Description = "داخل یک پوشش پلاستیکی شفاف یک ست نقشه‌کشی فنی پیدا کردم: پرگار، خط‌کش‌ها و نقاله. بعد از کلاس عصر در کارگاه ترسیم جا مانده بود.",
                CategoryId = categories["متفرقه"].Id,
                Type = ItemType.Found,
                Location = "ساختمان دانشکده فنی",
                EventDate = now.Date.AddDays(-12),
                ImagePath = "/uploads/items/seed-drawing-set.svg",
                Status = ItemStatus.Closed,
                UserId = byEmail["john@campusfind.local"].Id,
                CreatedAt = now.AddDays(-12).AddHours(-6),
                UpdatedAt = now.AddDays(-6)
            }
        };

        db.Items.AddRange(items);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Removes demo rows (sample items, their claims and seed account notifications) created
    /// by an older seed version so the current sample data can be seeded from scratch.
    /// Non-default categories that no longer reference any item are removed as well.
    /// </summary>
    private static async Task RemoveDemoDataAsync(ApplicationDbContext db)
    {
        var demoItemIds = await db.Items
            .AsNoTracking()
            .Where(i => SeedEmails.Contains(i.User!.Email!))
            .Select(i => i.Id)
            .ToListAsync();

        db.Notifications.RemoveRange(await db.Notifications
            .Where(n => SeedEmails.Contains(n.User!.Email!))
            .ToListAsync());

        db.Claims.RemoveRange(await db.Claims
            .Where(c => demoItemIds.Contains(c.ItemId))
            .ToListAsync());

        db.Items.RemoveRange(await db.Items
            .Where(i => demoItemIds.Contains(i.Id))
            .ToListAsync());

        await db.SaveChangesAsync();

        var defaultNames = DefaultCategories
            .Select(c => c.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        db.Categories.RemoveRange(await db.Categories
            .Where(c => !defaultNames.Contains(c.Name) && !c.Items.Any())
            .ToListAsync());

        if (db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync();
        }
    }

    private static async Task EnsureSampleClaimsAsync(ApplicationDbContext db)
    {
        if (await db.Claims.AnyAsync())
        {
            return;
        }

        var items = await db.Items.AsNoTracking().ToListAsync();
        var users = await db.Users
            .AsNoTracking()
            .Where(u => u.Email!.EndsWith("@campusfind.local") && u.StudentNumber != "STAFF-0001")
            .ToListAsync();

        var itemByTitle = items.ToDictionary(i => i.Title, StringComparer.OrdinalIgnoreCase);
        var userByEmail = users.ToDictionary(u => u.Email!, StringComparer.OrdinalIgnoreCase);

        if (itemByTitle.Count == 0 || userByEmail.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;
        var claims = new List<OwnershipClaim>();

        // Sample claims reference items and users by well-known values; when the database holds
        // foreign or renamed rows, the affected records are skipped instead of crashing startup.
        void AddClaim(
            string itemTitle,
            string email,
            string proofDescription,
            ClaimStatus status,
            string? adminNote,
            DateTime createdAt,
            DateTime? reviewedAt)
        {
            if (!itemByTitle.TryGetValue(itemTitle, out var item) ||
                !userByEmail.TryGetValue(email, out var user))
            {
                return;
            }

            claims.Add(new OwnershipClaim
            {
                ItemId = item.Id,
                UserId = user.Id,
                ProofDescription = proofDescription,
                Status = status,
                AdminNote = adminNote,
                CreatedAt = createdAt,
                ReviewedAt = reviewedAt
            });
        }

        AddClaim(
            "کتاب حسابان (ویرایش هشتم استوارت)",
            "john@campusfind.local",
            "این کتاب حسابان مال من است. نامم، سعید کریمی، با جوهر آبی روی صفحه اول نوشته شده و برگه‌های یادداشت زردرنگی روی تمرین‌های فصل ۴ دارم. می‌توانم دقیق بگویم چه استیکری روی عطف کتاب دارد.",
            ClaimStatus.Approved,
            "جزئیات مالکیت با توضیحات صفحه اول مطابقت داشت و در جلسه تحویل تأیید شد.",
            now.AddDays(-5),
            now.AddDays(-3));

        AddClaim(
            "کتاب حسابان (ویرایش هشتم استوارت)",
            "emma@campusfind.local",
            "فکر می‌کنم این کتاب مال من است. من هم درس حسابان دارم و هفته گذشته یک کتاب درسی را در کتابخانه گم کردم.",
            ClaimStatus.Rejected,
            "به‌طور خودکار رد شد؛ چون ادعای مالکیت دیگری برای این آیتم تأیید شده است.",
            now.AddDays(-5).AddHours(-1),
            now.AddDays(-3));

        AddClaim(
            "کیف پول چرم مشکی",
            "david@campusfind.local",
            "این کیف پول مال من است؛ کیف چرم مشکی دولایه‌ای با خط‌وخش کوچکی نزدیک جای کارت‌ها در سمت راست. داخل آن باید کارت دانشجویی، کارت اتوبوس و عکسی از سگم باشد. حدود ۲۰ هزار تومان پول نقد هم دارد.",
            ClaimStatus.Pending,
            null,
            now.AddDays(-1).AddHours(-2),
            null);

        AddClaim(
            "کلید خودرو با ریموت تویوتا",
            "john@campusfind.local",
            "کلید خودروی تویوتای من با آویز چوبی کوچک روباه گم شده است. آن آویز هدیه خواهرم بود.",
            ClaimStatus.Rejected,
            "جزئیات کلید مطابقت نداشت: مجموعه پیدا‌شده آویز روباه چوبی ندارد و به خودروی دیگری تعلق دارد.",
            now.AddDays(-2).AddHours(-3),
            now.AddDays(-1));

        AddClaim(
            "ساعت مچی نقره‌ای کاسیو",
            "alex@campusfind.local",
            "این ساعت نقره‌ای کاسیو با صفحه آبی و بند فلزی مال پدربزرگم است. گیره آن از وقتی در پارکینگ انداختمش کمی کج شده. اخیراً هم در ساعت‌فروشی داخل دانشگاه بندش کوتاه شده.",
            ClaimStatus.Approved,
            "جزئیات گیره کج‌شده مطابقت داشت. وسیله تحویل داده شد و به‌عنوان بازگردانده‌شده علامت خورد.",
            now.AddDays(-8),
            now.AddDays(-4));

        AddClaim(
            "محفظه شارژ ایرپاد پرو",
            "emma@campusfind.local",
            "روی پشت محفظه سفید ایرپاد پرو استیکرهای ستاره ریز دارد که خودم چسبانده‌ام. ایرپاد سمت چپ توری کمی تیره‌تری دارد. سریال آن در صورت نیاز قابل ارائه است.",
            ClaimStatus.Pending,
            null,
            now.AddDays(-1).AddHours(-6),
            null);

        db.Claims.AddRange(claims);
        await db.SaveChangesAsync();
    }

    private static async Task EnsureSampleNotificationsAsync(ApplicationDbContext db)
    {
        if (await db.Notifications.AnyAsync())
        {
            return;
        }

        var items = await db.Items.AsNoTracking().ToListAsync();
        var claims = await db.Claims.AsNoTracking().ToListAsync();
        var users = await db.Users
            .AsNoTracking()
            .Where(u => u.Email!.EndsWith("@campusfind.local") && u.StudentNumber != "STAFF-0001")
            .ToListAsync();

        var itemByTitle = items.ToDictionary(i => i.Title, StringComparer.OrdinalIgnoreCase);
        var userByEmail = users.ToDictionary(u => u.Email!, StringComparer.OrdinalIgnoreCase);

        if (itemByTitle.Count == 0 || userByEmail.Count == 0)
        {
            return;
        }

        itemByTitle.TryGetValue("کتاب حسابان (ویرایش هشتم استوارت)", out var calcBook);
        itemByTitle.TryGetValue("ساعت مچی نقره‌ای کاسیو", out var watch);
        itemByTitle.TryGetValue("کیف پول چرم مشکی", out var wallet);
        itemByTitle.TryGetValue("ماشین‌حساب گرافیکی TI-84", out var calculator);
        itemByTitle.TryGetValue("کاپشن پافر نورت‌فیس", out var jacket);

        var calcBookClaim = calcBook is null
            ? null
            : claims.FirstOrDefault(c => c.ItemId == calcBook.Id && c.Status == ClaimStatus.Approved);
        var watchClaim = watch is null
            ? null
            : claims.FirstOrDefault(c => c.ItemId == watch.Id && c.Status == ClaimStatus.Approved);

        var now = DateTime.UtcNow;
        var notifications = new List<Notification>();

        // Sample notifications reference items, claims and users by well-known values; rows whose
        // references are missing (foreign or renamed data) are skipped instead of crashing startup.
        void AddNotification(
            string email,
            string title,
            string message,
            bool isRead,
            DateTime createdAt,
            int? relatedItemId = null,
            int? relatedClaimId = null)
        {
            if (!userByEmail.TryGetValue(email, out var user))
            {
                return;
            }

            notifications.Add(new Notification
            {
                UserId = user.Id,
                Title = title,
                Message = message,
                IsRead = isRead,
                CreatedAt = createdAt,
                RelatedItemId = relatedItemId,
                RelatedClaimId = relatedClaimId
            });
        }

        if (calcBook is not null)
        {
            AddNotification(
                "john@campusfind.local",
                "ادعای شما تأیید شد",
                $"خبر خوب! ادعای مالکیت شما برای «{calcBook.Title}» تأیید شد. لطفاً برای دریافت وسیله با مدیریت دانشگاه هماهنگ کنید.",
                true,
                now.AddDays(-3),
                relatedClaimId: calcBookClaim?.Id);

            AddNotification(
                "david@campusfind.local",
                "ادعایی روی وسیله شما تأیید شد",
                $"ادعای مالکیتی برای وسیله یافته‌شده «{calcBook.Title}» تأیید شد. لطفاً وسیله را به مدیریت دانشگاه تحویل دهید تا به صاحبش برسد.",
                false,
                now.AddDays(-3),
                relatedItemId: calcBook.Id);
        }

        if (wallet is not null)
        {
            AddNotification(
                "sarah@campusfind.local",
                "ادعای جدیدی برای وسیله شما ثبت شد",
                $"کاربر دیگری برای وسیله یافته‌شده «{wallet.Title}» ادعای مالکیت ثبت کرده است.",
                false,
                now.AddDays(-1).AddHours(-2),
                relatedItemId: wallet.Id);
        }

        if (watch is not null)
        {
            AddNotification(
                "david@campusfind.local",
                "وسیله به صاحبش بازگردانده شد",
                $"آفرین! وسیله «{watch.Title}» که برایش ادعا ثبت کرده بودید تحویل داده شد و اکنون به‌عنوان بازگردانده‌شده علامت خورده است.",
                true,
                now.AddDays(-4),
                relatedClaimId: watchClaim?.Id);
        }

        if (calculator is not null)
        {
            AddNotification(
                "alex@campusfind.local",
                "گزارش شما ثبت شد",
                $"گزارش گمشده «{calculator.Title}» با موفقیت ثبت شد و پس از تأیید مدیر به‌صورت عمومی نمایش داده می‌شود.",
                false,
                now.AddDays(-2),
                relatedItemId: calculator.Id);
        }

        if (jacket is not null)
        {
            AddNotification(
                "sarah@campusfind.local",
                "گزارش شما رد شد",
                $"گزارش گمشده «{jacket.Title}» به دلیل ناقص بودن توضیحات رد شد. می‌توانید گزارش را ویرایش و دوباره ارسال کنید.",
                true,
                now.AddDays(-4),
                relatedItemId: jacket.Id);
        }

        db.Notifications.AddRange(notifications);
        await db.SaveChangesAsync();
    }
}
