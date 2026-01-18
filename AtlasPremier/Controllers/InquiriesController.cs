using AtlasPremier.Data;
using AtlasPremier.Models;
using Microsoft.AspNetCore.Mvc;

namespace AtlasPremier.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InquiriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit([Bind("TravelerName,TravelerEmail,Message,TourId,TenantId")] Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                inquiry.SubmittedAt = DateTime.UtcNow;
                _context.Add(inquiry);
                await _context.SaveChangesAsync();

                // Redirect to a "Thank You" state or back to the tour
                TempData["Success"] = "Your inquiry has been sent to the agency. They will contact you shortly!";
                return RedirectToAction("Details", "Tours", new { id = inquiry.TourId });
            }

            TempData["Error"] = "There was an issue sending your inquiry. Please check your details.";
            return RedirectToAction("Details", "Tours", new { id = inquiry.TourId });
        }
    }
}
