using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class Tourist : IMustHaveTenant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Passport Number")]
        public string PassportNumber { get; set; } = string.Empty;

        public string Nationality { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        // Security Requirement: Links this tourist to a specific agency
        public string TenantId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

