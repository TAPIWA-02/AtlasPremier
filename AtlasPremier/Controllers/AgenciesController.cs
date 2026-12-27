using AtlasPremier.Authorization;
using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AtlasPremier.Controllers
{
    [Authorize]
    public class AgenciesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthorizationService _authorizationService;
        private readonly PlatformOptions _platform;

        public AgenciesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuthorizationService authorizationService, IOptions<PlatformOptions> platform)
        {
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
            _platform = platform.Value;
        }

        // GET: Agencies/Index (The Master List)
        [Authorize(Policy = Policies.PlatformAdmin)]
        public async Task<IActionResult> Index()
        {
            var allAgencies = await _context.Tenants
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(allAgencies);
        }

        // GET: Agencies/Create
        public IActionResult Create()
        {
            return View(new CreateAgencyViewModel());
        }

        // POST: Agencies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAgencyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var isAdmin = (await _authorizationService.AuthorizeAsync(User, Policies.PlatformAdmin)).Succeeded;
            if (user.TenantId != null && !isAdmin)
            {
                ModelState.AddModelError(string.Empty, "Your account already manages an agency.");
                return View(model);
            }

            var identifier = model.Subdomain.ToLowerInvariant();
            if (await _context.Tenants.AnyAsync(t => t.Identifier == identifier))
            {
                ModelState.AddModelError(nameof(model.Subdomain), "This subdomain is already in use.");
                return View(model);
            }

            var newAgency = new Tenant
            {
                Name = model.Name,
                Identifier = identifier,
                ThemeColor = model.ThemeColor,
                WelcomeMessage = model.WelcomeMessage,
                ContactEmail = model.ContactEmail
            };

            _context.Tenants.Add(newAgency);
            // The person who creates an agency runs it. Admins keep the agency they already have.
            user.TenantId ??= newAgency.Id;
            await _context.SaveChangesAsync();

            var url = AgencyHost.GetUrl(Request, identifier, _platform.BaseDomain, "/Agency/Dashboard");
            TempData["Success"] = $"{newAgency.Name} is ready. Sign in at {url} to manage it.";
            return RedirectToAction(nameof(HomeController.Agencies), "Home");
        }
    }
}
