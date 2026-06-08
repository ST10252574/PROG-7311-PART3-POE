namespace SabeinGLMS.API.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private static readonly string[] AllowedExtensions = [".pdf"];

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public void ValidatePdf(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("A PDF file is required.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException("Only .pdf files are allowed. File type rejected: " + extension);
        }

        public async Task<string> SaveContractPdfAsync(IFormFile file)
        {
            ValidatePdf(file);

            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? "wwwroot", "uploads", "contracts");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/contracts/{fileName}";
        }
    }
}
