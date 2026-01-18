using AtlasPremier.Data;
using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.EntityFrameworkCore;

namespace AtlasPremier.Middleware
{
    public class TenantResolverMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolverMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService, ApplicationDbContext dbContext)
        {
            // 1. Get the host value (e.g., "safari.localhost:5248")
            string fullHost = context.Request.Host.Value.ToLower();

            // 2. Only try to resolve if there is a subdomain
            if (fullHost.Contains(".localhost") && !fullHost.StartsWith("localhost"))
            {
                // Extract the subdomain (the part before the first dot)
                var subdomain = fullHost.Split('.')[0];

                // 3. Look up the agency in the REAL database
                var tenant = await dbContext.Tenants
                    .FirstOrDefaultAsync(t => t.Identifier == subdomain);

                // 4. If found, set it as the current tenant
              
                if (tenant != null)
                {
                    // Make sure you are passing the tenant object, 
                    // and your SetTenant method saves the tenant.Id (the GUID)
                    tenantService.SetTenant(tenant);
                }
            }

            await _next(context);
        }

       
    }
}
