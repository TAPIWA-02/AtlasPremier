using AtlasPremier.Data;
using AtlasPremier.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AtlasPremier.Middleware
{
    /// <summary>Works out which agency a request is for from its subdomain, e.g. "safari.localhost:5248".</summary>
    public class TenantResolverMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantResolverMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService, ApplicationDbContext dbContext, IOptions<PlatformOptions> platform)
        {
            var subdomain = AgencyHost.GetSubdomain(context.Request.Host.Host, platform.Value.BaseDomain);

            if (subdomain != null)
            {
                var tenant = await dbContext.Tenants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Identifier == subdomain);

                if (tenant != null)
                {
                    tenantService.SetTenant(tenant);
                }
            }

            await _next(context);
        }
    }
}
