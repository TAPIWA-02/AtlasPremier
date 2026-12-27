using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class CreateAgencyViewModel : IValidatableObject
    {
        // Names the platform itself uses or may need
        private static readonly string[] ReservedSubdomains = { "www", "admin", "api", "app", "mail", "atlas" };

        [Required, StringLength(100), Display(Name = "Agency Name")]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(40, MinimumLength = 3), Display(Name = "Desired Subdomain (e.g., 'safari')")]
        [RegularExpression("^[a-zA-Z0-9]([a-zA-Z0-9-]*[a-zA-Z0-9])?$", ErrorMessage = "Use letters, numbers and hyphens only.")]
        public string Subdomain { get; set; } = string.Empty;

        [Required, EmailAddress, Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [StringLength(200), Display(Name = "Welcome Message")]
        public string? WelcomeMessage { get; set; }

        [Required, Display(Name = "Brand Color")]
        [RegularExpression(Tenant.ColorPattern, ErrorMessage = "Use a hex color such as #d4af37.")]
        public string ThemeColor { get; set; } = Tenant.DefaultColor;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ReservedSubdomains.Contains(Subdomain, StringComparer.OrdinalIgnoreCase))
            {
                yield return new ValidationResult("This subdomain is reserved.", new[] { nameof(Subdomain) });
            }
        }
    }
}
