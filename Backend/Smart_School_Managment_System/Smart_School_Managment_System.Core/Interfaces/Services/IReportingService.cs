using System.Threading.Tasks;

namespace Smart_School_Managment_System.Core.Interfaces.Services
{
    public interface IReportingService
    {
        /// <summary>
        /// إنشاء تقرير الطلاب (Excel)
        /// </summary>
        /// <returns>محتوى الملف كـ bytes</returns>
        Task<byte[]> GenerateStudentReportAsync();

        /// <summary>
        /// إنشاء تقرير مالي (Excel)
        /// </summary>
        /// <returns>محتوى الملف كـ bytes</returns>
        Task<byte[]> GenerateFinancialReportAsync();
    }
}
