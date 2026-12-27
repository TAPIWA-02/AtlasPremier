using AtlasPremier.Authorization;
using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Controllers
{
    [Authorize(Policy = Policies.AgencyStaff)]
    public class AgencyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantService _tenantService;
        private readonly IWebHostEnvironment _environment;

        public AgencyController(ApplicationDbContext context, ITenantService tenantService, IWebHostEnvironment environment)
        {
            _context = context;
            _tenantService = tenantService;
            _environment = environment;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Tours, Tourists and Inquiries are limited to this agency by the DbContext's tenant filter
            var monthAgo = DateTime.UtcNow.AddDays(-30);

            var viewModel = new AgencyDashboardViewModel
            {
                AgencyName = _tenantService.GetCurrentTenant()!.Name,
                TotalTours = await _context.Tours.CountAsync(),
                TotalTravelers = await _context.Tourists.CountAsync(),
                AveragePrice = await _context.Tours.AverageAsync(t => (decimal?)t.Price) ?? 0,
                InquiriesLast30Days = await _context.Inquiries.CountAsync(i => i.SubmittedAt >= monthAgo),
                RecentTravelers = await _context.Tourists.OrderByDescending(t => t.CreatedAt).Take(5).ToListAsync(),
                RecentInquiries = await _context.Inquiries.OrderByDescending(i => i.SubmittedAt).Take(5).ToListAsync()
            };

            return View(viewModel);
        }

        // GET: Agency/Inquiries
        public async Task<IActionResult> Inquiries()
        {
            var inquiries = await _context.Inquiries
                .Include(i => i.Tour)
                .OrderByDescending(i => i.SubmittedAt)
                .ToListAsync();

            return View(inquiries);
        }

        // GET: Agency/Settings
        public IActionResult Settings()
        {
            return View(_tenantService.GetCurrentTenant());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings([Bind("Name,WelcomeMessage,ThemeColor,ContactEmail")] Tenant form, IFormFile? logoFile)
        {
            var tenantId = _tenantService.GetTenantId();
            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);
            if (tenant == null) return NotFound();

            // The subdomain is not editable, so it is not on the form
            ModelState.Remove(nameof(Tenant.Identifier));

            string? logoExtension = null;
            if (logoFile is { Length: > 0 })
            {
                logoExtension = logoFile.Length <= LogoFile.MaxBytes ? await LogoFile.DetectExtensionAsync(logoFile) : null;
                if (logoExtension == null)
                {
                    ModelState.AddModelError("logoFile", "The logo must be a PNG, JPEG or WebP image of at most 2 MB.");
                }
            }

            if (!ModelState.IsValid)
            {
                form.LogoUrl = tenant.LogoUrl;
                return View(nameof(Settings), form);
            }

            tenant.Name = form.Name;
            tenant.WelcomeMessage = form.WelcomeMessage;
            tenant.ThemeColor = form.ThemeColor;
            tenant.ContactEmail = form.ContactEmail;

            var oldLogoUrl = tenant.LogoUrl;
            if (logoExtension != null)
            {
                tenant.LogoUrl = await SaveLogoAsync(tenant.Identifier, logoFile!, logoExtension);
            }

            await _context.SaveChangesAsync();

            // Only after the new logo is saved, and only files this page uploaded
            if (logoExtension != null && oldLogoUrl?.StartsWith("/uploads/logos/") == true)
            {
                var oldPath = Path.Combine(_environment.WebRootPath, "uploads", "logos", Path.GetFileName(oldLogoUrl));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            }

            TempData["Success"] = "Agency settings updated successfully!";
            return RedirectToAction(nameof(Settings));
        }

        private async Task<string> SaveLogoAsync(string identifier, IFormFile file, string extension)
        {
            var folder = Path.Combine(_environment.WebRootPath, "uploads", "logos");
            Directory.CreateDirectory(folder);

            var fileName = $"{identifier}-{Guid.NewGuid():N}{extension}";
            await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew);
            await file.CopyToAsync(stream);

            return "/uploads/logos/" + fileName;
        }
    }
}
