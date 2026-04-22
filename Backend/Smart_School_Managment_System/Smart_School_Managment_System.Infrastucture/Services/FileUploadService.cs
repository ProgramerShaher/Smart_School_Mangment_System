using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Infrastructure.Interfaces;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    /// <summary>
    /// خدمة رفع وإدارة الملفات
    /// File Upload and Management Service
    /// </summary>
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileUploadService> _logger;
        private const string UPLOADS_FOLDER = "uploads";

        public FileUploadService(
            IWebHostEnvironment environment,
            ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("الملف فارغ أو غير صالح");
                }

                var fileName = GenerateUniqueFileName(file.FileName);
                
                // Ensure WebRootPath is not null
                 string webRootPath = _environment.WebRootPath;
                if (string.IsNullOrEmpty(webRootPath))
                {
                    webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
                }

                var uploadsPath = Path.Combine(webRootPath, UPLOADS_FOLDER, folder);

                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var relativePath = $"/{UPLOADS_FOLDER}/{folder}/{fileName}";
                _logger.LogInformation("تم رفع الملف بنجاح: {FilePath}", relativePath);
                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء رفع الملف: {FileName}", file?.FileName);
                throw;
            }
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath)) return false;
                
                 string webRootPath = _environment.WebRootPath;
                if (string.IsNullOrEmpty(webRootPath))
                {
                    webRootPath = Path.Combine(_environment.ContentRootPath, "wwwroot");
                }

                var fullPath = Path.Combine(webRootPath, filePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    await Task.Run(() => File.Delete(fullPath));
                    _logger.LogInformation("تم حذف الملف بنجاح: {FilePath}", filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف الملف: {FilePath}", filePath);
                return false;
            }
        }

        public string GetFileUrl(string filePath)
        {
            return string.IsNullOrEmpty(filePath) ? string.Empty : filePath;
        }

        public bool ValidateFile(IFormFile file, string[] allowedExtensions, int maxSizeInMB = 5)
        {
            if (file == null || file.Length == 0) return false;
            var maxSizeInBytes = maxSizeInMB * 1024 * 1024;
            if (file.Length > maxSizeInBytes)
            {
                _logger.LogWarning("الملف {FileName} أكبر من الحد المسموح: {Size}MB", file.FileName, maxSizeInMB);
                return false;
            }
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Any(ext => ext == extension))
            {
                _logger.LogWarning("امتداد الملف {Extension} غير مسموح", extension);
                return false;
            }
            return true;
        }

        private string GenerateUniqueFileName(string originalFileName)
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var guid = Guid.NewGuid().ToString("N")[..8];
            var extension = Path.GetExtension(originalFileName);
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
            nameWithoutExtension = string.Join("_", nameWithoutExtension.Split(Path.GetInvalidFileNameChars()));
            return $"{timestamp}_{guid}_{nameWithoutExtension}{extension}";
        }
    }
}
