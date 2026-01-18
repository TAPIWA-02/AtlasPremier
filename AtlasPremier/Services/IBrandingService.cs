using AtlasPremier.Data;
using AtlasPremier.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Services
{
    public interface IBrandingService
    {
        Task<AgencyConfiguration?> GetAgencyBySlug(string slug);
    }

    public class BrandingService : IBrandingService
    {
        private readonly ApplicationDbContext _context;

        public BrandingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AgencyConfiguration?> GetAgencyBySlug(string slug)
        {
            return await _context.Agencies
                .FirstOrDefaultAsync(a => a.Slug == slug && a.IsActive);
        }


    }
}
