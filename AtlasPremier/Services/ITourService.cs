using AtlasPremier.Models;

namespace AtlasPremier.Services
{
    public interface ITourService
    {
        Task<IEnumerable<Tour>> GetAllGlobalToursAsync();
        // Changed to string to match your Tour.TenantId
        Task<IEnumerable<Tour>> GetToursByTenantAsync(string tenantId);
        Task<Tour?> GetTourByIdAsync(string id); // Changed to string to match your Tour.Id
        /// <summary>A tour a visitor may open here: one of this agency's, or any tour featured on the global hub.</summary>
        Task<Tour?> GetVisibleTourAsync(string id);
        Task CreateTourAsync(Tour tour);
        Task UpdateTourAsync(Tour tour);
        Task DeleteTourAsync(string id);
    }
}
