using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج أمر حذف طالب (Soft Delete) - Delete Student Command Handler
    /// يقوم بتعيين IsDeleted = true فقط (لا يحذف السجل فيزيائياً)
    /// UpdatedAt يتم تحديثه تلقائياً في DbContext
    /// يحافظ على البيانات في قاعدة البيانات لأغراض Audit Trail
    /// </summary>
    public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteStudentCommandHandler> _logger;

        public DeleteStudentCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteStudentCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
        /// معالجة أمر حذف طالب (Soft Delete)
        /// 
        /// آلية العمل:
        /// 1. تسجيل بداية العملية
        /// 2. البحث عن الطالب في قاعدة البيانات
        /// 3. التحقق من وجود الطالب
        /// 4. تعيين IsDeleted = true (حذف منطقي)
        /// 5. حفظ التغييرات (UpdatedAt يتم تحديثه تلقائياً)
        /// 6. تسجيل نجاح العملية
        /// 7. إرجاع true
        /// 
        /// ملاحظة مهمة:
        /// - السجل لا يُحذف فعلياً من قاعدة البيانات
        /// - Global Query Filter سيخفي هذا الطالب من جميع الاستعلامات تلقائياً
        /// - يمكن استرجاع البيانات لاحقاً إذا لزم الأمر
        /// </summary>
        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. تسجيل بداية العملية
                _logger.LogInformation("بدء عملية حذف الطالب (Soft Delete). المعرف: {StudentId}", request.Id);

                // 2. البحث عن الطالب
                var repository = _unitOfWork.Repository<Student>();
                var student = await repository.GetByIdAsync(request.Id);

                // 3. التحقق من وجود الطالب
                if (student == null)
                {
                    _logger.LogWarning("لم يتم العثور على الطالب. المعرف: {StudentId}", request.Id);
                    return false;
                }

                // 4. حذف منطقي (Soft Delete)
                // ملاحظة: DbContext.SaveChanges() سيحول هذا إلى IsDeleted = true تلقائياً
                repository.Delete(student);

                // 5. حفظ التغييرات
                await _unitOfWork.SaveChangesAsync();

                // 6. تسجيل نجاح العملية
                _logger.LogInformation("تم حذف الطالب بنجاح (Soft Delete). المعرف: {StudentId}, الاسم: {FullName}", 
                    student.Id, student.FullName);

                // 7. إرجاع النتيجة
                return true;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                _logger.LogError(ex, "خطأ أثناء حذف الطالب. المعرف: {StudentId}", request.Id);
                throw;
            }
        }
    }
}
