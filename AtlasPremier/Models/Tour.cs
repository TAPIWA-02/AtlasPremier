using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class Tour : IMustHaveTenant
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 12);

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        // --- Global Scaling Properties ---

        [Display(Name = "Featured on Global Hub")]
        public bool IsGlobalFeatured { get; set; } = false; // For the "National Discovery" page

        [Display(Name = "Premium Content Only")]
        public bool IsPremiumOnly { get; set; } = false; // If true, requires subscription to view details

        public string? Province { get; set; } // e.g., "Matabeleland North" for Victoria Falls

        // --- The Security Wall ---
        [Required]
        public string? TenantId { get; set; }
        public string? ImageUrl { get; set; }
        public string? Location { get; set; }
    }
}