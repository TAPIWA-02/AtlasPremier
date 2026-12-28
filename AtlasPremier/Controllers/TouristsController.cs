using AtlasPremier.Authorization;
using AtlasPremier.Data;
using AtlasPremier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Controllers
{
    [Authorize(Policy = Policies.AgencyStaff)]
    public class TouristsController : Controller
    {
        private const string EditableFields = "FullName,Email,PassportNumber,Nationality,DateOfBirth";

        private readonly ApplicationDbContext _context;

        public TouristsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tourists?q=name
        public async Task<IActionResult> Index(string? q)
        {
            // Because of our Global Query Filter, this ONLY returns
            // tourists belonging to the current agency!
            var tourists = _context.Tourists.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                tourists = tourists.Where(t => t.FullName.Contains(term) || t.Email.Contains(term) || t.Nationality.Contains(term));
                ViewData["Search"] = term;
            }

            return View(await tourists.OrderByDescending(t => t.CreatedAt).ToListAsync());
        }

        // GET: Tourists/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var tourist = await FindOwnTouristAsync(id);
            return tourist == null ? NotFound() : View(tourist);
        }

        // GET: Tourists/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tourists/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(EditableFields)] Tourist tourist)
        {
            if (!ModelState.IsValid) return View(tourist);

            // We DON'T set TenantId here manually.
            // Our 'SaveChangesAsync' in ApplicationDbContext handles it!
            _context.Tourists.Add(tourist);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Traveler profile created successfully."; // Trigger Toast
            return RedirectToAction(nameof(Index));
        }

        // GET: Tourists/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var tourist = await FindOwnTouristAsync(id);
            return tourist == null ? NotFound() : View(tourist);
        }

        // POST: Tourists/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind(EditableFields)] Tourist form)
        {
            var tourist = await FindOwnTouristAsync(id);
            if (tourist == null) return NotFound();

            if (!ModelState.IsValid)
            {
                form.Id = tourist.Id;
                return View(form);
            }

            tourist.FullName = form.FullName;
            tourist.Email = form.Email;
            tourist.PassportNumber = form.PassportNumber;
            tourist.Nationality = form.Nationality;
            tourist.DateOfBirth = form.DateOfBirth;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Traveler profile updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Tourists/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var tourist = await FindOwnTouristAsync(id);
            return tourist == null ? NotFound() : View(tourist);
        }

        // POST: Tourists/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tourist = await FindOwnTouristAsync(id);
            if (tourist != null)
            {
                _context.Tourists.Remove(tourist);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Traveler records removed securely."; // Trigger Toast
            }

            return RedirectToAction(nameof(Index));
        }

        // The tenant filter limits this to the current agency's travelers
        private Task<Tourist?> FindOwnTouristAsync(int id) => _context.Tourists.FirstOrDefaultAsync(t => t.Id == id);
    }
}
