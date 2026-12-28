namespace AtlasPremier.Services
{
    /// <summary>Decides whether an uploaded file is an image we are willing to serve back to visitors.</summary>
    public static class LogoFile
    {
        public const long MaxBytes = 2 * 1024 * 1024;

        private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        /// <summary>
        /// Returns the extension to store the file under, or null if it is not a PNG, JPEG or WebP image.
        /// The type comes from the file's first bytes, because the name and content type are chosen by the sender.
        /// </summary>
        public static async Task<string?> DetectExtensionAsync(IFormFile file)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            if (read < header.Length) return null;

            if (header.AsSpan(0, 8).SequenceEqual(PngSignature)) return ".png";
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return ".jpg";
            if (header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return ".webp";

            return null;
        }
    }
}
