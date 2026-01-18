using Microsoft.AspNetCore.Identity;

namespace AtlasPremier.Models
{
    public class ApplicationUser : IdentityUser
    {
        // This links every user to a specific Agency (Tenant)
        public string? TenantId { get; set; }

        // You can add more custom fields here later, like 'VipStatus'
        public bool IsVip { get; set; } = false;
    }
}
