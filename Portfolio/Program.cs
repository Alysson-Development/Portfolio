using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Portfolio.Components;
using Portfolio.Data;
using Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Portfolio");
var databaseConfigured = !string.IsNullOrWhiteSpace(connectionString);

if (!databaseConfigured && !builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException(
        "ConnectionStrings:Portfolio is not configured.");
}

if (databaseConfigured && builder.Environment.IsProduction())
    AzureBlobStorageService.ValidateConfiguration(builder.Configuration);

var isDemoMode = builder.Environment.IsDevelopment() && !databaseConfigured;
var persistenceAvailability = new PersistenceAvailability(databaseConfigured, isDemoMode);
builder.Services.AddSingleton<IPersistenceAvailability>(persistenceAvailability);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpContextAccessor();

if (databaseConfigured)
    builder.Services.AddScoped<IStorageService, AzureBlobStorageService>();
else
    builder.Services.AddScoped<IStorageService, UnavailableStorageService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<ISiteLanguageService, SiteLanguageService>();
builder.Services.AddScoped<AdminEditingLanguageState>();
builder.Services.AddScoped<IGeneralAdminService, GeneralAdminService>();
builder.Services.AddScoped<ISiteInterfaceTextAdminService, SiteInterfaceTextAdminService>();
builder.Services.AddScoped<IAboutAdminService, AboutAdminService>();
builder.Services.AddScoped<IContactAdminService, ContactAdminService>();
builder.Services.AddScoped<ITechnologyAdminService, TechnologyAdminService>();
builder.Services.AddScoped<IProjectAdminService, ProjectAdminService>();
builder.Services.AddScoped<IExperienceAdminService, ExperienceAdminService>();
builder.Services.AddScoped<ThemeCssService>();
builder.Services.AddScoped<PortfolioStructureInitializer>();

if (databaseConfigured)
{
    builder.Services.AddPooledDbContextFactory<PortfolioDbContext>(o =>
        o.UseNpgsql(connectionString!));
}
else
{
    builder.Services.AddSingleton<IDbContextFactory<PortfolioDbContext>, UnavailablePortfolioDbContextFactory>();
}

builder.Services.AddScoped<IPortfolioContentService, PortfolioContentService>();
if (databaseConfigured)
    builder.Services.AddScoped<IPublicPortfolioDataService, DatabasePublicPortfolioDataService>();
else if (isDemoMode)
    builder.Services.AddScoped<IPublicPortfolioDataService, DemoPortfolioDataService>();
builder.Services.AddSingleton<IPasswordHasher<string>, PasswordHasher<string>>();
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
    o.ForwardLimit = 1;
    if (builder.Environment.IsProduction())
    {
        // Render's proxy addresses can change; the container is reached publicly through Render's proxy.
        o.KnownIPNetworks.Clear();
        o.KnownProxies.Clear();
    }
});
var configuredAdminPassword = builder.Configuration["Admin:Password"];
var adminPasswordHash = string.IsNullOrEmpty(configuredAdminPassword)
    ? null
    : new PasswordHasher<string>().HashPassword("admin", configuredAdminPassword);
builder.Services.AddSingleton(new AdminPasswordHash(adminPasswordHash ?? string.Empty));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/admin/login";
    o.Cookie.Name = "Portfolio.Admin";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = builder.Environment.IsProduction()
        ? CookieSecurePolicy.Always
        : CookieSecurePolicy.SameAsRequest;
    o.SlidingExpiration = true;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(o => o.AddFixedWindowLimiter("admin-login", x =>
{
    x.PermitLimit = 5;
    x.Window = TimeSpan.FromMinutes(5);
    x.QueueLimit = 0;
}));
var app = builder.Build();
app.UseForwardedHeaders();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseWhen(context => !context.Request.Path.StartsWithSegments("/projects"),
    branch => branch.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));
app.UseWhen(context => !context.Request.Path.Equals("/health", StringComparison.OrdinalIgnoreCase),
    branch => branch.UseHttpsRedirection());

if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments(
                "/images/demo",
                StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        await next();
    });
}

app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.StartsWithSegments("/admin") && !ctx.Request.Path.StartsWithSegments("/admin/login") &&
        !ctx.Request.Path.StartsWithSegments("/admin/session") && !(ctx.User.Identity?.IsAuthenticated ?? false))
    {
        ctx.Response.Redirect("/admin/login");
        return;
    }

    await next();
});
app.MapPost("/admin/session", async (HttpContext ctx, IServiceProvider services, IPasswordHasher<string> hasher) =>
{
    var storedHash = services.GetRequiredService<AdminPasswordHash>().Value;
    if (string.IsNullOrEmpty(storedHash))
        return Results.Problem("Configure Admin__Password in the environment before signing in.", statusCode: 503);
    var form = await ctx.Request.ReadFormAsync();
    var candidate = form["password"].ToString();
    if (hasher.VerifyHashedPassword("admin", storedHash, candidate) == PasswordVerificationResult.Failed)
        return Results.Redirect("/admin/login?error=1");
    var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "admin")],
        CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    return Results.Redirect("/admin");
}).RequireRateLimiting("admin-login");
app.MapPost("/admin/logout", async (HttpContext c) =>
{
    await c.SignOutAsync();
    return Results.Redirect("/admin/login");
});
app.MapPost("/admin/assets/upload/{assetKind}", async (string assetKind, HttpRequest request, IAssetService assets, IPersistenceAvailability persistence) =>
{
    if (!persistence.IsAvailable)
        return Results.Problem(persistence.UnavailableMessage, statusCode: StatusCodes.Status503ServiceUnavailable);

    if (!Enum.TryParse<Portfolio.Models.AssetKind>(assetKind, true, out var kind))
        return Results.BadRequest("Invalid asset type.");
    var form = await request.ReadFormAsync();
    var file = form.Files.GetFile("file");
    if (file is null) return Results.BadRequest("No file was supplied.");
    await using var content = file.OpenReadStream();
    try
    {
        var asset = await assets.UploadAsync(new Portfolio.Services.AssetUpload(content, file.FileName, file.ContentType, kind, file.Length), request.HttpContext.RequestAborted);
        return Results.Ok(new { asset.Id, url = asset.BlobUrl, asset.ContentType, asset.Kind });
    }
    catch (InvalidOperationException exception)
    {
        return Results.BadRequest(new { detail = exception.Message });
    }
}).RequireAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/assets/fonts/{assetId:int}", async (int assetId, IAssetService assets, IPersistenceAvailability persistence, HttpContext context) =>
{
    if (!persistence.IsAvailable)
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);

    var font = await assets.GetFontStreamAsync(assetId, context.RequestAborted);
    if (font is null)
        return Results.NotFound();

    context.Response.Headers.CacheControl = "public, max-age=3600";
    return Results.Stream(font, "font/ttf");
});
app.MapGet("/theme.css", async (ThemeCssService themes, HttpContext context) =>
{
    context.Response.Headers.CacheControl = "no-cache, no-store";
    if (!persistenceAvailability.IsAvailable)
        return Results.Content(":root{}", "text/css");

    var css = await themes.GetCssAsync(context.RequestAborted);
    return Results.Content(css, "text/css");
});
var applyMigrationsOnStartup = builder.Configuration.GetValue<bool?>("Database:ApplyMigrationsOnStartup")
    ?? databaseConfigured;

if (persistenceAvailability.IsAvailable)
{
    await using var scope = app.Services.CreateAsyncScope();
    var factory = scope.ServiceProvider
        .GetRequiredService<IDbContextFactory<PortfolioDbContext>>();

    await using var db = await factory.CreateDbContextAsync();

    var pendingMigrations = (await db.Database.GetPendingMigrationsAsync()).ToArray();
    if (pendingMigrations.Length > 0)
    {
        if (!applyMigrationsOnStartup)
        {
            throw new InvalidOperationException(
                $"The database has pending migrations ({string.Join(", ", pendingMigrations)}). "
                + "Apply them before starting the site or set Database:ApplyMigrationsOnStartup=true.");
        }

        app.Logger.LogInformation(
            "Applying pending database migrations: {Migrations}",
            string.Join(", ", pendingMigrations));
        await db.Database.MigrateAsync();
    }

    var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
    if (appliedMigrations.Contains(
            PortfolioStructureInitializer.ContentArchitectureMigrationId,
            StringComparer.Ordinal))
    {
        await scope.ServiceProvider
            .GetRequiredService<PortfolioStructureInitializer>()
            .InitializeAsync();
    }
    else
    {
        app.Logger.LogWarning(
            "Portfolio structural initialization skipped because migration {MigrationId} is not applied.",
            PortfolioStructureInitializer.ContentArchitectureMigrationId);
    }
}

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
