using AtlasPremier.Authorization;
using AtlasPremier.Data;
using AtlasPremier.Middleware;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.Configure<PlatformOptions>(builder.Configuration.GetSection("Platform"));

builder.Services.AddScoped<IAuthorizationHandler, AgencyAccessHandler>();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.AgencyStaff, policy => policy.RequireAuthenticatedUser().AddRequirements(new AgencyStaffRequirement()))
    .AddPolicy(Policies.PlatformAdmin, policy => policy.RequireAuthenticatedUser().AddRequirements(new PlatformAdminRequirement()));

// Register our Scoped service
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<ITourService, TourService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Prices are in US dollars, so format and parse numbers the same way on every server.
app.UseRequestLocalization("en-US");

// MapStaticAssets only knows the files that existed at build time, so logos uploaded
// while the site is running need the regular static file middleware.
var uploadsPath = Path.Combine(app.Environment.WebRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    OnPrepareResponse = context => context.Context.Response.Headers.XContentTypeOptions = "nosniff"
});

app.UseRouting();

app.UseMiddleware<TenantResolverMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
