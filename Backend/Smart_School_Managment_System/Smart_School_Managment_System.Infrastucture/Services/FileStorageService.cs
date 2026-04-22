using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Smart_School_Managment_System.Core.Interfaces.Services;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    public class FileStorageService : IFileService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FileStorageService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string folderName)
        {
            if (fileStream == null || fileStream.Length == 0)
                throw new ArgumentException("File stream is empty");

            // 1. Prepare Path
            string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", folderName);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // 2. Generate Unique Filename
            string extension = Path.GetExtension(fileName);
            string uniqueFileName = $"{Guid.NewGuid()}{extension}";
            string filePath = Path.Combine(uploadPath, uniqueFileName);

            // 3. Save File
            using (var localFileStream = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(localFileStream);
            }

            // 4. Return Relative URL
            // Ensure forward slashes for URLs
            return $"/uploads/{folderName}/{uniqueFileName}";
        }

        public void DeleteFile(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return;

            // Convert URL to File Path
            // Example URL: /uploads/students/image.jpg
            // Remove leading slash if exists
            string relativePath = fileUrl.TrimStart('/', '\\');
            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
