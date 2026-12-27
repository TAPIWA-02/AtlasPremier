using AtlasPremier.Models;

namespace AtlasPremier.Services
{
    public interface ITenantService
    {
        /// <summary>The Id of the agency whose site is open, or null on the main site.</summary>
        string? GetTenantId();
        Tenant? GetCurrentTenant();
        void SetTenant(Tenant tenant);
    }

    public class TenantService : ITenantService
    {
        private Tenant? _currentTenant;

        public string? GetTenantId() => _currentTenant?.Id;
        public Tenant? GetCurrentTenant() => _currentTenant;
        public void SetTenant(Tenant tenant) => _currentTenant = tenant;
    }
}
