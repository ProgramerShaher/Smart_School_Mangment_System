using System.IO;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Core.Interfaces.Services
{
    public interface IFileService
    {
        /// <summary>
        /// حفظ ملف في النظام
        /// </summary>
        /// <param name="fileStream">مجرى الملف</param>
        /// <param name="fileName">اسم الملف الأصلي</param>
        /// <param name="folderName">المجلد الفرعي (مثال: students, employees)</param>
        /// <returns>رابط الملف المحفوظ</returns>
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string folderName);

        /// <summary>
        /// حذف ملف من النظام
        /// </summary>
        /// <param name="fileUrl">رابط الملف</param>
        void DeleteFile(string fileUrl);
    }
}
