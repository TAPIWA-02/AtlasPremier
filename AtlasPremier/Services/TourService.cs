using AtlasPremier.Data;
using AtlasPremier.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Services
{
    public class TourService : ITourService
    {
        private readonly ApplicationDbContext _context;

    public TourService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tour>> GetAllGlobalToursAsync()
    {
        return await _context.Tours
            .OrderByDescending(t => t.IsGlobalFeatured)
            .ToListAsync();
    }

    public async Task<IEnumerable<Tour>> GetToursByTenantAsync(string tenantId)
    {
        return await _context.Tours
            .Where(t => t.TenantId == tenantId)
            .ToListAsync();
    }

    public async Task<Tour?> GetTourByIdAsync(string id)
    {
        return await _context.Tours.FindAsync(id);
    }

    public async Task<Tour?> GetVisibleTourAsync(string id)
    {
        return await _context.Tours
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id && (t.IsGlobalFeatured || t.TenantId == _context.CurrentTenantId));
    }

    public async Task CreateTourAsync(Tour tour)
    {
        _context.Tours.Add(tour);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTourAsync(Tour tour)
    {
        _context.Tours.Update(tour);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTourAsync(string id)
    {
        var tour = await _context.Tours.FindAsync(id);
        if (tour != null)
        {
            _context.Tours.Remove(tour);
            await _context.SaveChangesAsync();
        }
    }
}
}