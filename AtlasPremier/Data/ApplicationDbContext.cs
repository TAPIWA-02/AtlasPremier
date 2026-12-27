using AtlasPremier.Models;
using AtlasPremier.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AtlasPremier.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ITenantService _tenantService;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantService tenantService)
             : base(options)
        {
            _tenantService = tenantService;
        }

        // Read each time it is needed. The context is created before the middleware knows which
        // agency the request is for, so a value stored in the constructor would always be empty.
        public string? CurrentTenantId => _tenantService.GetTenantId();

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


            // Only entities that belong to an agency get the tenant filter
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(IMustHaveTenant).IsAssignableFrom(entityType.ClrType))
                {
                    typeof(ApplicationDbContext)
                        .GetMethod(nameof(ApplyTenantFilter), BindingFlags.Instance | BindingFlags.NonPublic)!
                        .MakeGenericMethod(entityType.ClrType)
                        .Invoke(this, new object[] { builder });
                }
            }
        }

        // The model is built once and reused for every request, so the filter must refer to the
        // context's property. EF then reads the current agency for each query.
        private void ApplyTenantFilter<TEntity>(ModelBuilder builder) where TEntity : class, IMustHaveTenant
        {
            builder.Entity<TEntity>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyTenantRules();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyTenantRules();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyTenantRules()
        {
            foreach (var entry in ChangeTracker.Entries<IMustHaveTenant>())
            {
                if (entry.State == EntityState.Added && string.IsNullOrEmpty(entry.Entity.TenantId))
                {
                    entry.Entity.TenantId = CurrentTenantId
                        ?? throw new InvalidOperationException($"{entry.Metadata.ClrType.Name} must belong to an agency.");
                }
                else if (entry.State == EntityState.Modified)
                {
                    // A saved record never moves to another agency
                    entry.Property(nameof(IMustHaveTenant.TenantId)).IsModified = false;
                }
            }
        }
    }
}
