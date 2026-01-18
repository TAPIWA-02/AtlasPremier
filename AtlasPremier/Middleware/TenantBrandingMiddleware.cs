using AtlasPremier.Services;

namespace AtlasPremier.Middleware
{
    public class TenantBrandingMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantBrandingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IBrandingService brandingService)
        {
            // 1. Get the host (e.g., horizon.atlaspremier.com)
            var host = context.Request.Host.Host;

            // 2. Logic to extract the slug (first part of the domain)
            // For local testing: if using localhost, we can use a query string like ?agency=horizon
            string slug = host.Split('.')[0];

            if (host.Contains("localhost"))
            {
                slug = context.Request.Query["agency"].ToString() ?? "atlas-global";
            }

            // 3. Fetch the agency branding from our Service
            var agency = await brandingService.GetAgencyBySlug(slug);

            if (agency != null)
            {
                // Store the agency data in the request items so the Frontend can see it
                context.Items["CurrentAgency"] = agency;
            }

            await _next(context);
        }
    }
}