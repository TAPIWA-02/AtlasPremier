using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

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
            [RegularExpression(ColorPattern, ErrorMessage = "Use a hex color such as #d4af37.")]
            public string? ThemeColor { get; set; }

            public const string ColorPattern = "^#[0-9a-fA-F]{6}$";
            public const string DefaultColor = "#d4af37";

            /// <summary>ThemeColor for use in CSS: always a plain hex color, whatever is stored.</summary>
            public string AccentColor =>
                ThemeColor != null && Regex.IsMatch(ThemeColor, ColorPattern) ? ThemeColor : DefaultColor;
    }
}
