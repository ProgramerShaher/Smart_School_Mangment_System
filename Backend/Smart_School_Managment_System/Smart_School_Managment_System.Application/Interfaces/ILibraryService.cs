using Smart_School_Managment_System.Application.DTOs.Library;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Interfaces
{
    /// <summary>
    /// واجهة خدمة المكتبة
    /// Library Service Interface
    /// </summary>
    public interface ILibraryService
    {
        /// <summary>
        /// استعارة كتاب
        /// Borrow a book
        /// </summary>
        Task<LoanDto> BorrowBookAsync(long studentId, long bookCopyId);

        /// <summary>
        /// إرجاع كتاب
        /// Return a book
        /// </summary>
        Task<LoanDto> ReturnBookAsync(long loanId, string returnCondition);

        /// <summary>
        /// حساب الغرامة
        /// Calculate fine (1 SAR per day after due date)
        /// </summary>
        Task<decimal> CalculateFineAsync(long loanId);

        /// <summary>
        /// البحث عن كتب
        /// Search books
        /// </summary>
        Task<List<BookDto>> SearchBooksAsync(string query);

        /// <summary>
        /// الحصول على الاستعارات المتأخرة
        /// Get overdue loans
        /// </summary>
        Task<List<LoanDto>> GetOverdueLoansAsync();

        /// <summary>
        /// إحصائيات المكتبة
        /// Library statistics
        /// </summary>
        Task<LibraryStatisticsDto> GetLibraryStatisticsAsync();
    }
}
