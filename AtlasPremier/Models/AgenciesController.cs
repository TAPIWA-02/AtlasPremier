using AtlasPremier.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Models
{
    public class AgenciesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AgenciesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Agencies/Index (The Master List)
        public async Task<IActionResult> Index()
        {
            // We use IgnoreQueryFilters to see ALL agencies, not just one
            var allAgencies = await _context.Tenants
                .IgnoreQueryFilters()
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(allAgencies);
        }
        // GET: Agencies/Create
        public IActionResult Create()
        {
            return View(new AtlasPremier.Models.CreateAgencyViewModel());
        }

        // POST: Agencies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AtlasPremier.Models.CreateAgencyViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if subdomain is already taken
                var exists = await _context.Tenants.IgnoreQueryFilters()
                    .AnyAsync(t => t.Identifier == model.Subdomain.ToLower());

                if (exists)
                {
                    ModelState.AddModelError("Subdomain", "This subdomain is already in use.");
                    return View(model);
                }

                // Create the new Tenant (Agency)
                var newAgency = new Tenant
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = model.Name,
                    Identifier = model.Subdomain.ToLower(),
                    ThemeColor = model.ThemeColor,
                    WelcomeMessage = model.WelcomeMessage,
                    ContactEmail = model.ContactEmail
                };

                _context.Tenants.Add(newAgency);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Agency Created Successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
