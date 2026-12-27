using AtlasPremier.Authorization;
using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Controllers
{
    // Index and Details are public. Everything else is for the agency's own staff.
    [Authorize(Policy = Policies.AgencyStaff)]
    public class ToursController : Controller
    {
        private const string EditableFields = "Title,Description,Price,Province,IsGlobalFeatured,IsPremiumOnly,ImageUrl";

        private readonly ApplicationDbContext _context;
        private readonly ITenantService _tenantService;
        private readonly ITourService _tourService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public ToursController(ApplicationDbContext context, ITenantService tenantService, ITourService tourService,
            UserManager<ApplicationUser> userManager, IAuthorizationService authorizationService)
        {
            _userManager = userManager;
            _authorizationService = authorizationService;
            _context = context;
            _tenantService = tenantService;
            _tourService = tourService;
        }

        // GET: Tours
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            // The main site has no catalog of its own
            if (_tenantService.GetCurrentTenant() == null)
            {
                return RedirectToAction(nameof(HomeController.GlobalDiscovery), "Home");
            }

            return View(await _context.Tours.OrderBy(t => t.Title).ToListAsync());
        }

        // GET: Tours/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(string id)
        {
            var tour = await _tourService.GetVisibleTourAsync(id);
            if (tour == null) return NotFound();

            // Premium tours show their full description to VIP travelers and the agency's staff only
            ViewData["Locked"] = tour.IsPremiumOnly
                && (await _userManager.GetUserAsync(User))?.IsVip != true
                && !(await _authorizationService.AuthorizeAsync(User, Policies.AgencyStaff)).Succeeded;

            return View(tour);
        }

        // GET: Tours/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(EditableFields)] Tour tour)
        {
            if (!ModelState.IsValid) return View(tour);

            // The DbContext sets TenantId to the current agency
            _context.Tours.Add(tour);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tour Package successfully published to your catalog!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Tours/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var tour = await FindOwnTourAsync(id);
            return tour == null ? NotFound() : View(tour);
        }

        // POST: Tours/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind(EditableFields)] Tour form)
        {
            var tour = await FindOwnTourAsync(id);
            if (tour == null) return NotFound();

            if (!ModelState.IsValid)
            {
                form.Id = tour.Id;
                return View(form);
            }

            tour.Title = form.Title;
            tour.Description = form.Description;
            tour.Price = form.Price;
            tour.Province = form.Province;
            tour.IsGlobalFeatured = form.IsGlobalFeatured;
            tour.IsPremiumOnly = form.IsPremiumOnly;
            tour.ImageUrl = form.ImageUrl;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tour package updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Tours/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var tour = await FindOwnTourAsync(id);
            return tour == null ? NotFound() : View(tour);
        }

        // POST: Tours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var tour = await FindOwnTourAsync(id);
            if (tour != null)
            {
                _context.Tours.Remove(tour);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tour package deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        // The tenant filter limits this to the current agency's tours
        private Task<Tour?> FindOwnTourAsync(string id) => _context.Tours.FirstOrDefaultAsync(t => t.Id == id);
    }
}
