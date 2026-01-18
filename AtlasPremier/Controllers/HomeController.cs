using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace AtlasPremier.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantService _tenantService;

        // COMBINED CONSTRUCTOR: We bring in both services at once
        public HomeController(ApplicationDbContext context, ITenantService tenantService)
        {
            _context = context;
            _tenantService = tenantService;
        }

        public IActionResult Index()
        {
            // Get the tenant that was set by the middleware
            var currentTenant = _tenantService.GetCurrentTenant();

            // Pass it to the View!
            return View(currentTenant);
        }

        public async Task<IActionResult> Agencies()
        {
            // We ignore tenant filters to see all global agencies in the directory
            var agencies = await _context.Tenants
                .IgnoreQueryFilters()
                .ToListAsync();

            return View(agencies);
        }
        public async Task<IActionResult> GlobalDiscovery()
        {
            // Now _context is safely injected and will NOT be null
            var globalTours = await _context.Tours
                .IgnoreQueryFilters()
                .Where(t => t.IsGlobalFeatured)
                .ToListAsync();

            return View(globalTours);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        // Ultra Mode Footer Pages
      
        public IActionResult Help() => View();
        public IActionResult Developer() => View();
        public IActionResult Terms() => View();

       
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}