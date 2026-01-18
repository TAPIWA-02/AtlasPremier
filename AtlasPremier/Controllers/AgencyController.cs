using AtlasPremier.Data;
using AtlasPremier.Models;

using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Controllers
{
    //[Authorize(Roles = "AgencyAdmin")]
    public class AgencyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantService _tenantService;
        private readonly ITourService _tourService;
        private readonly IWebHostEnvironment _environment;

        public AgencyController(ApplicationDbContext context, ITourService tourService, ITenantService tenantService, IWebHostEnvironment environment)
        {
            _context = context;
            _tenantService = tenantService;
            _environment = environment;
            _tourService = tourService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var currentTenant = _tenantService.GetCurrentTenant();
            if (currentTenant == null) return RedirectToAction("Index", "Home");

            // 1. Fetch Tours (already isolated by your service/filter)
            var tours = await _tourService.GetToursByTenantAsync(currentTenant.Id);

            // 2. Fetch Tourists (Automated isolation via Global Query Filter in DbContext)
            var travelers = await _context.Tourists
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            // 3. Build the Ultra ViewModel
            var viewModel = new AgencyDashboardViewModel
            {
                AgencyName = currentTenant.Name,
                TotalTours = tours.Count(),
                TotalTravelers = travelers.Count(),
                TotalRevenue = tours.Sum(t => t.Price), // Real DB logic
                ActiveInquiries = 12, // Placeholder for future CRM module
                RecentTravelers = travelers.Take(5).ToList(),
                FeaturedTours = tours.Take(3).ToList(),

                RecentInquiries = await _context.Inquiries
            .OrderByDescending(i => i.SubmittedAt)
            .Take(5)
            .ToListAsync()

            };

            return View(viewModel);
        }

        // GET: Agency/Settings
        public async Task<IActionResult> Settings()
        {
            var currentTenant = _tenantService.GetCurrentTenant();
            if (currentTenant == null) return RedirectToAction("Index", "Home");

            return View(currentTenant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings(string name, string welcomeMessage, string themeColor, string contactEmail, IFormFile? logoFile)
        {
            var tenantId = _tenantService.GetTenantId();
            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId);

            if (tenant == null) return NotFound();

            tenant.Name = name;
            tenant.WelcomeMessage = welcomeMessage;
            tenant.ThemeColor = themeColor;
            tenant.ContactEmail = contactEmail;

            if (logoFile != null && logoFile.Length > 0)
            {
                try
                {
                    string fileName = $"{tenant.Identifier}-{Guid.NewGuid().ToString().Substring(0, 4)}{Path.GetExtension(logoFile.FileName)}";
                    string uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "logos");

                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await logoFile.CopyToAsync(stream);
                    }

                    if (!string.IsNullOrEmpty(tenant.LogoUrl))
                    {
                        var oldPath = Path.Combine(_environment.WebRootPath, tenant.LogoUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }

                    tenant.LogoUrl = "/uploads/logos/" + fileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error uploading logo: " + ex.Message);
                    return View("Settings", tenant);
                }
            }

            _context.Update(tenant);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Agency settings updated successfully!";
            return RedirectToAction(nameof(Settings));
        }
    }
}