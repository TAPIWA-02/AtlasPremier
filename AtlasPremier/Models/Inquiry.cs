using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class Inquiry
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        [Required]
        public string TravelerName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string TravelerEmail { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public string TourId { get; set; } = string.Empty;
        public virtual Tour? Tour { get; set; }

        // The "Double Lock": Links the lead to the specific Agency
        public string TenantId { get; set; } = string.Empty;
    }
}
