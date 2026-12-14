using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Services.Concrete;
using MYAcademy_AirbnbProject.Settings;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// LOCALIZATION
// ======================================================

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

var supportedCultures = new[]
{
    new CultureInfo("tr-TR"),
    new CultureInfo("en-US"),
    new CultureInfo("de-DE")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("tr-TR");

    options.SupportedCultures = supportedCultures;

    options.SupportedUICultures = supportedCultures;

    // Önce kullanıcının dil tercihi cookie üzerinden okunur.
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(),
        new QueryStringRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});


// MongoDB Settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));


// AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);


// Dependency Injection
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IAppUserService, AppUserService>();
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IPasswordHasher<Admin>, PasswordHasher<Admin>>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IReviewInvitationService, ReviewInvitationService>();

builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddHttpClient<ITravelRecommendationService, TravelRecommendationService>();
builder.Services.AddHttpClient<IReviewAnalysisService, ReviewAnalysisService>();


// Email Settings
builder.Services
    .AddOptions<EmailSettings>()
    .Bind(builder.Configuration.GetSection("EmailSettings"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/AdminAuth/Login";

        options.AccessDeniedPath = "/AdminAuth/AccessDenied";

        options.Cookie.Name = "Stayora.Admin.Auth";

        options.Cookie.HttpOnly = true;

        options.Cookie.IsEssential = true;

        options.Cookie.SameSite = SameSiteMode.Lax;

        options.Cookie.SecurePolicy =
            builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromHours(8);

        options.SlidingExpiration = true;
    });


// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireRole("Admin");
    });
});


// MVC + Localization
builder.Services
    .AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();


var app = builder.Build();

// ======================================================
// DATABASE INITIALIZATION
// ======================================================

var startupLogger = app.Services.GetRequiredService<ILogger<Program>>();

using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment())
    {
        startupLogger.LogInformation(
            "Stayora data seeding started.");

        await StayoraDataSeeder.SeedAsync(scope.ServiceProvider);

        startupLogger.LogInformation(
            "Stayora data seeding completed.");
    }

    var reviewService = scope.ServiceProvider
        .GetRequiredService<IReviewService>();

    await reviewService.EnsureIndexesAsync();

    startupLogger.LogInformation(
        "Review MongoDB indexes initialized.");
}

// ======================================================
// HTTP REQUEST PIPELINE
// ======================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Kullanıcının dil tercihini controller ve Razor çalışmadan önce belirle.
app.UseRequestLocalization();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
