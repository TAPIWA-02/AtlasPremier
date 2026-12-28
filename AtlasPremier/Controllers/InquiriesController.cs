using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Mvc;

namespace AtlasPremier.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITourService _tourService;

        public InquiriesController(ApplicationDbContext context, ITourService tourService)
        {
            _context = context;
            _tourService = tourService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit([Bind("TravelerName,TravelerEmail,Message,TourId")] Inquiry inquiry)
        {
            var tour = await _tourService.GetVisibleTourAsync(inquiry.TourId);
            if (tour == null) return NotFound();

            if (ModelState.IsValid)
            {
                inquiry.SubmittedAt = DateTime.UtcNow;
                // The lead belongs to whoever owns the tour, never to what the form says
                inquiry.TenantId = tour.TenantId;
                _context.Inquiries.Add(inquiry);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Your inquiry has been sent to the agency. They will contact you shortly!";
            }
            else
            {
                TempData["Error"] = "There was an issue sending your inquiry. Please check your details.";
            }

            return RedirectToAction("Details", "Tours", new { id = inquiry.TourId });
        }
    }
}
