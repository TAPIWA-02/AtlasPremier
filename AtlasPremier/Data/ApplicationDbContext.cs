using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection.Emit;

namespace AtlasPremier.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
       
        private readonly ITenantService _tenantService;
        private readonly string? _tenantId;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantService tenantService)
             : base(options)
        {
            // 2. Assign the injected service to your field
            _tenantService = tenantService;
            _tenantId = _tenantService.GetTenantId();
            _tenantId = tenantService.GetTenantId();
        }

        public DbSet<Tour> Tours { get; set; }
        public DbSet<Tourist> Tourists { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }
        public DbSet<AgencyConfiguration> Agencies { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Fix the Decimal precision for Price
            builder.Entity<Tour>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Entity<AgencyConfiguration>()
                .HasIndex(a => a.Slug)
                .IsUnique();

            builder.Entity<AgencyConfiguration>().HasData(
        new AgencyConfiguration
        {
            Id = Guid.Parse("d288d646-c222-4217-80f0-c65112678f8b"), // Fixed ID
            AgencyName = "Atlas Global Premier",
            Slug = "atlas-global",
            PrimaryColorHex = "#0F172A", // Dark Slate
            SecondaryColorHex = "#38BDF8", // Sky Blue
            SupportEmail = "vip-support@atlaspremier.com",
            IsActive = true
        },
        new AgencyConfiguration
        {
            Id = Guid.Parse("a112b334-e555-4617-90f0-d75112678f9c"),
            AgencyName = "Horizon Travels",
            Slug = "horizon",
            PrimaryColorHex = "#7C3AED", // Royal Purple
            SecondaryColorHex = "#F472B6", // Rose
            SupportEmail = "bookings@horizontravel.com",
            IsActive = true
        }
    );


            // ONLY apply the Tenant Filter to classes that have the IMustHaveTenant interface
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(IMustHaveTenant).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                    // Ensure _tenantId is the GUID of the agency, not just the word "safari"
                    var body = System.Linq.Expressions.Expression.Equal(
                        System.Linq.Expressions.Expression.Property(parameter, "TenantId"),
                        System.Linq.Expressions.Expression.Constant(_tenantId) // This must be the Guid ID
                    );
                    builder.Entity(entityType.ClrType).HasQueryFilter(System.Linq.Expressions.Expression.Lambda(body, parameter));
                }
            }
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // AUTOMATION: Automatically set the TenantId whenever a new record is saved
            foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = _tenantId ?? "unknown";
            }
            return base.SaveChangesAsync(cancellationToken);

            //foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>())
            //{
            //    if (entry.State == EntityState.Added)
            //    {
            //        // If we forgot to set it in the controller, set it here
            //        if (string.IsNullOrEmpty(entry.Entity.TenantId))
            //        {
            //            entry.Entity.TenantId = _tenantId;
            //        }
            //    }
            //}
            //return base.SaveChangesAsync(cancellationToken);

        }


    }
}