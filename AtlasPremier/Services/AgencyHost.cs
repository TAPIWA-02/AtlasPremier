namespace AtlasPremier.Services
{
    /// <summary>Converts between host names and agency identifiers (subdomains).</summary>
    public static class AgencyHost
    {
        private const string Localhost = "localhost";

        /// <summary>Returns "safari" for "safari.localhost" or "safari.{baseDomain}", otherwise null.</summary>
        public static string? GetSubdomain(string host, string? baseDomain)
        {
            foreach (var root in new[] { Localhost, baseDomain })
            {
                if (string.IsNullOrWhiteSpace(root)) continue;

                var suffix = "." + root.Trim().Trim('.');
                if (!host.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) continue;

                var subdomain = host[..^suffix.Length].ToLowerInvariant();
                return subdomain.Length == 0 || subdomain == "www" || subdomain.Contains('.') ? null : subdomain;
            }

            return null;
        }

        /// <summary>The address of an agency's site, on the scheme and port of the current request.</summary>
        public static string GetUrl(HttpRequest request, string identifier, string? baseDomain, string path = "/")
        {
            var host = request.Host.Host;
            var isLocal = host.Equals(Localhost, StringComparison.OrdinalIgnoreCase)
                || host.EndsWith("." + Localhost, StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(baseDomain);
            var root = isLocal ? Localhost : baseDomain!.Trim().Trim('.');
            var port = request.Host.Port is int p ? $":{p}" : string.Empty;

            return $"{request.Scheme}://{identifier}.{root}{port}{path}";
        }
    }
}
