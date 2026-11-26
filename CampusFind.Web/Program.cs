using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using CampusFind.Infrastructure.Data;
using CampusFind.Infrastructure.Identity;
using CampusFind.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// Razor HTML-encodes non-ASCII output by default (e.g. Persian text would become
// "&#x6A9;..." entities). Allowing all Unicode ranges keeps the markup readable
// UTF-8 while still escaping HTML-sensitive characters.
builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));

// ---------------------------------------------------------------------------
// Data access: SQL Server by default. The optional SQLite demo mode lets the
// application run without a SQL Server instance for quick demonstrations.
// ---------------------------------------------------------------------------
const string sqliteDemoConnectionString = "Data Source=CampusFindDemo.db";
var useSqliteDemo = builder.Configuration.GetValue<bool>("Database:UseSqliteDemoMode");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (useSqliteDemo)
    {
        options.UseSqlite(builder.Configuration.GetValue<string>("Database:SqliteDemoConnectionString")
            ?? sqliteDemoConnectionString);
    }
    else
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

// ---------------------------------------------------------------------------
// Identity with the two application roles.
// ---------------------------------------------------------------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<CampusFind.Infrastructure.Identity.PersianIdentityErrorDescriber>();

// Expose the full name as a claim for the shared layout.
builder.Services.AddTransient<IUserClaimsPrincipalFactory<ApplicationUser>, CampusFind.Web.Security.AppClaimsPrincipalFactory>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Home/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// ---------------------------------------------------------------------------
// Application services.
// ---------------------------------------------------------------------------
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddScoped<IImageStorageService, ImageStorageService>();

builder.Services.AddControllersWithViews(options =>
{
    // Automatically protect every unsafe HTTP verb (POST/PUT/DELETE) against CSRF.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Use the Persian culture so framework-generated formatting matches the RTL UI.
// The culture is switched to the Gregorian calendar because <input type="date">
// submits ISO (Gregorian) dates and model binding uses the request culture.
var persianCulture = new CultureInfo("fa-IR");
persianCulture.DateTimeFormat.Calendar = new GregorianCalendar();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(persianCulture);
    options.SupportedCultures = new List<CultureInfo> { persianCulture, new("en-US") };
    options.SupportedUICultures = new List<CultureInfo> { persianCulture, new("en-US") };
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Database initialization: apply migrations and seed development data.
// ---------------------------------------------------------------------------
await InitializeDatabaseAsync(app);

// ---------------------------------------------------------------------------
// Middleware pipeline.
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

/// <summary>Creates or migrates the database and runs the idempotent seeder.</summary>
static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInit");

    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        if (app.Configuration.GetValue<bool>("Database:UseSqliteDemoMode"))
        {
            // Demo mode uses EnsureCreated because the shipped migrations target SQL Server.
            await db.Database.EnsureCreatedAsync();
        }
        else
        {
            await db.Database.MigrateAsync();
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await DbSeeder.SeedAsync(db, userManager, roleManager);
    }
    catch (Exception ex)
    {
        logger.LogError(ex,
            "Database initialization failed. Verify that SQL Server is reachable and the connection string is correct.");
        throw;
    }
}
