using System.Globalization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Mcp;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

var builder = WebApplication.CreateBuilder(args);
var dataPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataPath);

var connection = builder.Configuration.GetConnectionString("Clinic") ??
    new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(dataPath, "veteriner.db"),
        ForeignKeys = true
    }.ToString();

builder.Services.AddDbContext<ClinicDbContext>(options => options.UseSqlite(connection));
var dataProtection = builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(dataPath, "keys")))
    .SetApplicationName("VeterinerKlinigi");
if (OperatingSystem.IsWindows())
    dataProtection.ProtectKeysWithDpapi();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<ClinicDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddAuthentication()
    .AddBearerToken(IdentityConstants.BearerScheme, options =>
        options.BearerTokenExpiration = TimeSpan.FromMinutes(30));
builder.Services.AddAuthorization(options => options.AddPolicy("McpMember", policy => policy
    .AddAuthenticationSchemes(IdentityConstants.BearerScheme)
    .RequireAuthenticatedUser()
    .RequireRole(Roles.Member)));
builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<ClinicTools>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/hesap/giris";
    options.AccessDeniedPath = "/hesap/erisim-engellendi";
});
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<ClinicCatalog>();
builder.Services.AddScoped<AppointmentScheduler>();
builder.Services.AddScoped<AppointmentWorkflow>();
builder.Services.AddScoped<VeterinarianDirectory>();
builder.Services.AddScoped<PetProfiles>();
builder.Services.AddScoped<VaccinationRecords>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/hata");
    app.UseHsts();
    app.UseHttpsRedirection();
}

var turkish = CultureInfo.GetCultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkish),
    SupportedCultures = [turkish],
    SupportedUICultures = [turkish]
});
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization("McpMember");

await DatabaseSetup.InitializeAsync(app.Services, app.Environment, app.Configuration);
await app.RunAsync();
