namespace Fiorello.Services.Interfaces
{
    public interface IFileService
    {
        string GenerateUniqueFileName(string fileName);
        string GeneratePath(string folder, string fileName);
        Task UploadAsync(IFormFile file, string path);
        void DeleteAsync(string path);
    }
}
