using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class Tenant 
    {
            [Key]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            [Required]           
        public string Identifier { get; set; } = string.Empty;// e.g., "safari" or "mountain"

        [Required] 
        public string Name { get; set; } = string.Empty;// e.g., "Safari Agency"
       
           

            // --- Layer 10: Branding Stones ---

            [Display(Name = "Agency Logo URL")]
            public string? LogoUrl { get; set; }

            [Display(Name = "Welcome Message")]
            public string? WelcomeMessage { get; set; }

            [Display(Name = "Contact Email")]
            [EmailAddress]
            public string? ContactEmail { get; set; }

            // We will use LogoUrl for the path to keep it simple
            [Display(Name = "Theme Color")]
            public string? ThemeColor { get; set; }
    }
}
