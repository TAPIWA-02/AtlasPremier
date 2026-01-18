using AtlasPremier.Models;

namespace AtlasPremier.Services
{
    public interface ITenantService
    {
        string? GetTenantId();
        Tenant? GetCurrentTenant();
        void SetTenant(Tenant tenant);
    }

    public class TenantService : ITenantService
    {
        private Tenant? _currentTenant;

        public string? GetTenantId()
             {
            // Ensure this returns the Guid string from the Tenant object
            return _currentTenant?.Id ?? "unknown";
        }
        public Tenant? GetCurrentTenant() => _currentTenant;
        public void SetTenant(Tenant tenant) => _currentTenant = tenant;
       
       
    }
}
