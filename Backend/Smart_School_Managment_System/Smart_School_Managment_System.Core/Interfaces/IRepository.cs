using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Core.Interfaces
{
    /// <summary>
    /// واجهة المستودع العامة - Generic Repository Pattern
    /// توفر عمليات CRUD الأساسية لجميع الكيانات
    /// </summary>
    /// <typeparam name="T">نوع الكيان الذي يرث من EntityBase</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// الحصول على كيان بواسطة المعرف
        /// </summary>
        Task<T> GetByIdAsync(long id);

        /// <summary>
        /// الحصول على جميع الكيانات
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// البحث عن كيانات بشرط معين
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// الحصول على كيان واحد بشرط معين
        /// </summary>
        Task<T> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// إضافة كيان جديد
        /// </summary>
        Task<T> AddAsync(T entity);

        /// <summary>
        /// إضافة مجموعة من الكيانات
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// تحديث كيان موجود
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// حذف كيان (Soft Delete)
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// حذف مجموعة من الكيانات (Soft Delete)
        /// </summary>
        void DeleteRange(IEnumerable<T> entities);

        /// <summary>
        /// التحقق من وجود كيان بشرط معين
        /// </summary>
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// عد الكيانات بشرط معين
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    }
}
