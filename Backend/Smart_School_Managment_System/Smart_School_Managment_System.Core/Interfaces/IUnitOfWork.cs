using System;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Core.Interfaces
{
    /// <summary>
    /// واجهة وحدة العمل - Unit of Work Pattern
    /// تضمن تنفيذ جميع العمليات في معاملة واحدة (Transaction)
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// الحصول على مستودع لكيان معين
        /// </summary>
        IRepository<T> Repository<T>() where T : class;

        /// <summary>
        /// حفظ جميع التغييرات في قاعدة البيانات
        /// </summary>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// بدء معاملة جديدة
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// تأكيد المعاملة
        /// </summary>
        Task CommitTransactionAsync();

        /// <summary>
        /// التراجع عن المعاملة
        /// </summary>
        Task RollbackTransactionAsync();
    }
}
