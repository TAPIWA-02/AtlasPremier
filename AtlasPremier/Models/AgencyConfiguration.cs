using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class AgencyConfiguration
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string AgencyName { get; set; } = string.Empty;

        // The "Subdomain" used to identify the agency (e.g., 'sunset-travel')
        [Required]
        public string Slug { get; set; } = string.Empty;

        // UI Customization
        public string PrimaryColorHex { get; set; } = "#1E3A8A"; // Default Professional Blue
        public string SecondaryColorHex { get; set; } = "#64748B";
        public string LogoUrl { get; set; } = "/images/default-logo.png";

        // Business Contact
        public string SupportEmail { get; set; } = string.Empty;
        public string WebsiteUrl { get; set; } = string.Empty;

        // Status
        public bool IsActive { get; set; } = true;
    }
}
