using AtlasPremier.Models;

namespace AtlasPremier.Services
{
    public interface ITourService
    {
        Task<IEnumerable<Tour>> GetAllGlobalToursAsync();
        // Changed to string to match your Tour.TenantId
        Task<IEnumerable<Tour>> GetToursByTenantAsync(string tenantId);
        Task<Tour?> GetTourByIdAsync(string id); // Changed to string to match your Tour.Id
        Task CreateTourAsync(Tour tour);
        Task UpdateTourAsync(Tour tour);
        Task DeleteTourAsync(string id);
    }
}
