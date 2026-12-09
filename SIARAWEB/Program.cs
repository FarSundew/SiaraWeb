using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;

// IMPORTANTE: Configuración de licencia y fuentes de QuestPDF
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;
QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
QuestPDF.Settings.UseSystemFonts = true;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la Cadena de Conexión a SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Configurar Data Protection con cifrado de llaves en reposo
var dataProtection = builder.Services.AddDataProtection()
    .PersistKeysToDbContext<ApplicationDbContext>()
    .SetApplicationName("SIARAWEB");

if (OperatingSystem.IsWindows())
{
    dataProtection.ProtectKeysWithDpapi(protectToLocalMachine: true);
}

// 3. Configurar Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.AllowedForNewUsers = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// Validar Security Stamp cada 1 minuto para revocación ágil de sesiones deshabilitadas o con cambio de rol
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(1));

// Configuración reforzada de cookies de autenticación
// En servidores de prueba internos sin SSL, configurar AppSettings:RequireHttps = false en appsettings.Production.json
bool requireHttps = builder.Configuration.GetValue<bool>("AppSettings:RequireHttps", true);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = requireHttps ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// ⭐ REGISTRAR SERVICIO DE PDF, GESTIÓN DE PERIODOS Y COMPRESIÓN HTTP
builder.Services.AddScoped<PdfGeneratorService>();
builder.Services.AddScoped<IAcademicPeriodService, AcademicPeriodService>();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.Services.AddControllersWithViews(options =>
{
    var policy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Identity", "/Account/Manage");

    string[] publicIdentityPages =
    [
        "/Account/Login",
        "/Account/Logout",
        "/Account/ForgotPassword",
        "/Account/ForgotPasswordConfirmation",
        "/Account/ResetPassword",
        "/Account/ResetPasswordConfirmation",
        "/Account/Lockout",
        "/Account/AccessDenied"
    ];

    foreach (var page in publicIdentityPages)
    {
        options.Conventions.AllowAnonymousToAreaPage("Identity", page);
    }
});

var app = builder.Build();

// Asegurar que exista el directorio de custodia de evidencias fuera de wwwroot
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "App_Data", "uploads", "documentos"));

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    if (requireHttps)
    {
        app.UseHsts();
    }
}

if (requireHttps)
{
    app.UseHttpsRedirection();
}
app.UseResponseCompression();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Bloquear acceso estático directo a PDFs subidos si existen en wwwroot/uploads
        if (ctx.Context.Request.Path.StartsWithSegments("/uploads"))
        {
            ctx.Context.Response.StatusCode = StatusCodes.Status403Forbidden;
            ctx.Context.Response.ContentLength = 0;
            ctx.Context.Response.Body = Stream.Null;
            return;
        }
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=604800");
    }
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// DATA SEEDING
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        string[] rolesDelSistema = ["Administrador", "JefeGeneral", "JefeCarrera", "Docente"];

        foreach (var rol in rolesDelSistema)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(rol));
                if (!roleResult.Succeeded)
                {
                    logger.LogError("Error al crear el rol {Rol}: {Errors}", rol, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
            }
        }

        var adminEmail = builder.Configuration["SeedAdmin:Email"] ?? "admin@tecnm.mx";
        var adminPassword = builder.Configuration["SeedAdmin:Password"];
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("DATA SEEDING: 'SeedAdmin:Password' no está configurado en las variables de entorno ni en appsettings. Se omite la creación del administrador inicial para no utilizar credenciales por defecto inseguras.");
            }
            else
            {
                var nuevoAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Administrador del Sistema",
                    IsActive = true
                };

                var result = await userManager.CreateAsync(nuevoAdmin, adminPassword);

                if (result.Succeeded)
                {
                    var roleAssignResult = await userManager.AddToRoleAsync(nuevoAdmin, "Administrador");
                    if (!roleAssignResult.Succeeded)
                    {
                        logger.LogError("Error al asignar rol Administrador: {Errors}", string.Join(", ", roleAssignResult.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    logger.LogError("Error al crear el usuario administrador inicial: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Ocurrió un error al sembrar los roles y el administrador.");
    }
}

app.Run();