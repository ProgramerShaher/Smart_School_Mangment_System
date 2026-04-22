using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Interfaces
{
    /// <summary>
    /// واجهة خدمة رفع وإدارة الملفات
    /// File Upload and Management Service Interface
    /// </summary>
    public interface IFileUploadService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        string GetFileUrl(string filePath);
        bool ValidateFile(IFormFile file, string[] allowedExtensions, int maxSizeInMB = 5);
    }
}
