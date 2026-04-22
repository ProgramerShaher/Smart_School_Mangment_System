using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Files Controller - إدارة رفع وحذف الملفات
    /// Handles file upload, download, and deletion operations
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileUploadService _fileUploadService;

        // الامتدادات المسموحة
        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private readonly string[] _allowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
        private readonly string[] _allAllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

        public FilesController(IFileUploadService fileUploadService)
        {
            _fileUploadService = fileUploadService;
        }

        /// <summary>
        /// رفع ملف واحد
        /// Upload a single file
        /// </summary>
        /// <param name="file">الملف المراد رفعه</param>
        /// <param name="folder">اسم المجلد (students, parents, documents)</param>
        /// <returns>المسار النسبي للملف</returns>
        [HttpPost("upload")]
        [ProducesResponseType(typeof(FileUploadResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromQuery] string folder = "documents")
        {
            try
            {
                // التحقق من الملف
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { message = "الملف فارغ أو غير صالح" });
                }

                // التحقق من صحة الملف
                if (!_fileUploadService.ValidateFile(file, _allAllowedExtensions, 5))
                {
                    return BadRequest(new { message = "الملف غير صالح. الحد الأقصى 5MB والامتدادات المسموحة: jpg, jpeg, png, gif, pdf, doc, docx, xls, xlsx" });
                }

                // رفع الملف
                var filePath = await _fileUploadService.UploadFileAsync(file, folder);

                return Ok(new FileUploadResponse
                {
                    FilePath = filePath,
                    FileName = file.FileName,
                    FileSize = file.Length,
                    Message = "تم رفع الملف بنجاح"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ أثناء رفع الملف: {ex.Message}" });
            }
        }

        /// <summary>
        /// رفع عدة ملفات دفعة واحدة
        /// Upload multiple files at once
        /// </summary>
        /// <param name="files">قائمة الملفات</param>
        /// <param name="folder">اسم المجلد</param>
        /// <returns>قائمة المسارات</returns>
        [HttpPost("upload-multiple")]
        [ProducesResponseType(typeof(List<FileUploadResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UploadMultipleFiles(List<IFormFile> files, [FromQuery] string folder = "documents")
        {
            try
            {
                if (files == null || !files.Any())
                {
                    return BadRequest(new { message = "لم يتم إرسال أي ملفات" });
                }

                var responses = new List<FileUploadResponse>();

                foreach (var file in files)
                {
                    if (file.Length > 0 && _fileUploadService.ValidateFile(file, _allAllowedExtensions, 5))
                    {
                        var filePath = await _fileUploadService.UploadFileAsync(file, folder);
                        responses.Add(new FileUploadResponse
                        {
                            FilePath = filePath,
                            FileName = file.FileName,
                            FileSize = file.Length,
                            Message = "تم رفع الملف بنجاح"
                        });
                    }
                }

                return Ok(responses);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ أثناء رفع الملفات: {ex.Message}" });
            }
        }

        /// <summary>
        /// حذف ملف
        /// Delete a file
        /// </summary>
        /// <param name="filePath">المسار النسبي للملف</param>
        /// <returns>نتيجة الحذف</returns>
        [HttpDelete]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteFile([FromQuery] string filePath)
        {
            try
            {
                var result = await _fileUploadService.DeleteFileAsync(filePath);
                
                if (result)
                {
                    return Ok(new { message = "تم حذف الملف بنجاح" });
                }

                return NotFound(new { message = "الملف غير موجود" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ أثناء حذف الملف: {ex.Message}" });
            }
        }
    }

    /// <summary>
    /// استجابة رفع الملف
    /// File Upload Response DTO
    /// </summary>
    public class FileUploadResponse
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string Message { get; set; }
    }
}
