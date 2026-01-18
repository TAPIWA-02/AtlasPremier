using System.ComponentModel.DataAnnotations;

namespace AtlasPremier.Models
{
    public class CreateAgencyViewModel
    {
        [Required, Display(Name = "Agency Name")]
        public string Name { get; set; } = string.Empty;

        [Required, Display(Name = "Desired Subdomain (e.g., 'safari')")]
        public string Subdomain { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string ContactEmail { get; set; } = string.Empty;

        [Display(Name = "Welcome Message")]
        public string WelcomeMessage { get; set; } = string.Empty;

        [Display(Name = "Brand Color (Hex Code)")]
        public string ThemeColor { get; set; } = "#0d6efd";
    }
}
