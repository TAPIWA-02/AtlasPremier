using AtlasPremier.Data;
using AtlasPremier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Controllers
{
    [Authorize]
    public class TouristsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TouristsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tourists
        public async Task<IActionResult> Index()
        {
            // Because of our Global Query Filter, this ONLY returns 
            // tourists belonging to the current agency!
            var tourists = await _context.Tourists
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(tourists);
        }

        // GET: Tourists/Create
        public IActionResult Create()
        {
            return View();
        }
     

        // POST: Tourists/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Email,PassportNumber,Nationality,DateOfBirth")] Tourist tourist)
        {
            if (ModelState.IsValid)
            {
                // We DON'T set TenantId here manually. 
                // Our 'SaveChangesAsync' in ApplicationDbContext handles it!
                _context.Add(tourist);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Traveler profile created successfully."; // Trigger Toast
                return RedirectToAction(nameof(Index));
            }
            return View(tourist);
        }
        [HttpPost]
       

        [HttpPost]
       
        // GET: Tourists/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tourist = await _context.Tourists
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tourist == null) return NotFound();

            return View(tourist);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // The Global Filter ensures you can't edit a tourist from another agency
            var tourist = await _context.Tourists.FindAsync(id);
            if (tourist == null) return NotFound();

            return View(tourist);
        }

        // POST: Tourists/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,PassportNumber,Nationality,DateOfBirth,TenantId")] Tourist tourist)
        {
            if (id != tourist.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tourist);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TouristExists(tourist.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tourist);
        }

        // GET: Tourists/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tourist = await _context.Tourists
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tourist == null) return NotFound();

            return View(tourist);
        }

        // POST: Tourists/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tourist = await _context.Tourists.FindAsync(id);
            if (tourist != null)
            {
                _context.Tourists.Remove(tourist);
                TempData["Success"] = "Traveler records removed securely."; // Trigger Toast
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
     
        private bool TouristExists(int id)
        {
            return _context.Tourists.Any(e => e.Id == id);
        }
    }
}