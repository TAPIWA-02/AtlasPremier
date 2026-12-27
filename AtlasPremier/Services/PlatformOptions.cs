namespace AtlasPremier.Services
{
    /// <summary>The "Platform" section of the configuration.</summary>
    public class PlatformOptions
    {
        /// <summary>
        /// The domain agencies live under in production, e.g. "atlaspremier.com" for
        /// "safari.atlaspremier.com". "*.localhost" always works, for local development.
        /// </summary>
        public string? BaseDomain { get; set; }

        /// <summary>
        /// Emails of the people who run the platform. They can open every agency and the
        /// agency list. Keep these in user secrets or environment variables, not in the repository.
        /// </summary>
        public List<string> AdminEmails { get; set; } = new();
    }
}
