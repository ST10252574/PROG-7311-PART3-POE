namespace SabeinGLMS.API.Services
{
    public interface IFileService
    {
        Task<string> SaveContractPdfAsync(IFormFile file);
        void ValidatePdf(IFormFile file);
    }
}
