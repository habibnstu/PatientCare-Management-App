namespace PatientCare.Utility
{
    // Accepts only real JPG, PNG or GIF pictures and stores them under a random name.
    public static class ImageUpload
    {
        private const int MaxBytes = 2 * 1024 * 1024;

        public const string Rule = "The picture must be a JPG, PNG or GIF file up to 2 MB.";

        public static bool IsValid(IFormFile file) =>
            file.Length > 0 && file.Length <= MaxBytes && ExtensionFor(file) != null;

        public static async Task<string> SaveAsync(IFormFile file, string webRoot)
        {
            var folder = Path.Combine(webRoot, "Images");
            Directory.CreateDirectory(folder);

            var name = Guid.NewGuid().ToString("N") + ExtensionFor(file);
            await using var target = new FileStream(Path.Combine(folder, name), FileMode.CreateNew);
            await file.CopyToAsync(target);
            return "/Images/" + name;
        }

        // The type is read from the first bytes of the file, not from its name.
        private static string? ExtensionFor(IFormFile file)
        {
            Span<byte> head = stackalloc byte[4];
            using var stream = file.OpenReadStream();
            if (stream.ReadAtLeast(head, head.Length, throwOnEndOfStream: false) < head.Length) return null;

            if (head[0] == 0xFF && head[1] == 0xD8 && head[2] == 0xFF) return ".jpg";
            if (head.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return ".png";
            if (head.SequenceEqual("GIF8"u8)) return ".gif";
            return null;
        }
    }
}
