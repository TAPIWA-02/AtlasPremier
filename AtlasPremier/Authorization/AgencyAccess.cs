using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AtlasPremier.Authorization
{
    public static class Policies
    {
        /// <summary>Signed in and working for the agency whose site is open (or a platform admin).</summary>
        public const string AgencyStaff = nameof(AgencyStaff);

        /// <summary>Signed in with a confirmed email listed in Platform:AdminEmails.</summary>
        public const string PlatformAdmin = nameof(PlatformAdmin);
    }

    public class AgencyStaffRequirement : IAuthorizationRequirement { }

    public class PlatformAdminRequirement : IAuthorizationRequirement { }

    public class AgencyAccessHandler : IAuthorizationHandler
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITenantService _tenantService;
        private readonly PlatformOptions _platform;

        public AgencyAccessHandler(UserManager<ApplicationUser> userManager, ITenantService tenantService, IOptions<PlatformOptions> platform)
        {
            _userManager = userManager;
            _tenantService = tenantService;
            _platform = platform.Value;
        }

        public async Task HandleAsync(AuthorizationHandlerContext context)
        {
            var pending = context.PendingRequirements
                .Where(r => r is AgencyStaffRequirement or PlatformAdminRequirement)
                .ToList();
            if (pending.Count == 0 || context.User.Identity?.IsAuthenticated != true) return;

            var user = await _userManager.GetUserAsync(context.User);
            if (user == null) return;

            var isAdmin = user.EmailConfirmed
                && _platform.AdminEmails.Contains(user.Email ?? string.Empty, StringComparer.OrdinalIgnoreCase);
            var tenantId = _tenantService.GetTenantId();

            foreach (var requirement in pending)
            {
                var allowed = requirement is PlatformAdminRequirement
                    ? isAdmin
                    // Agency pages only make sense on an agency's own site, for admins too.
                    : tenantId != null && (isAdmin || user.TenantId == tenantId);

                if (allowed) context.Succeed(requirement);
            }
        }
    }
}
