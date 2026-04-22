using Microsoft.EntityFrameworkCore.Storage;
using Smart_School_Managment_System.Core.Interfaces;
using Smart_School_Managment_System.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Repositories
{
    /// <summary>
    /// تطبيق وحدة العمل - Unit of Work Implementation
    /// يضمن تنفيذ جميع العمليات في معاملة واحدة (Transaction)
    /// يتكامل مع CQRS Pattern
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SchoolDbContext _context;
        private readonly Dictionary<Type, object> _repositories;
        private IDbContextTransaction _transaction;

        public UnitOfWork(SchoolDbContext context)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
        }

        /// <summary>
        /// الحصول على مستودع لكيان معين
        /// يستخدم Caching لتجنب إنشاء مستودعات متعددة لنفس الكيان
        /// </summary>
        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new Repository<T>(_context);
            }

            return (IRepository<T>)_repositories[type];
        }

        /// <summary>
        /// حفظ جميع التغييرات في قاعدة البيانات
        /// يتم استدعاؤه من Command Handlers في CQRS
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// بدء معاملة جديدة
        /// </summary>
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        /// <summary>
        /// تأكيد المعاملة
        /// </summary>
        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        /// <summary>
        /// التراجع عن المعاملة
        /// </summary>
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// تحرير الموارد
        /// </summary>
        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}
