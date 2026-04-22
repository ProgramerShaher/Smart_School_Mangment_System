using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    /// <summary>
    /// أمر إنشاء مادة دراسية جديدة - Create Subject Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع SubjectDto عند النجاح
    /// </summary>
    public class CreateSubjectCommand : IRequest<SubjectDto>
    {
        /// <summary>
        /// اسم المادة (مطلوب) - مثال: "الرياضيات"
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// كود المادة (مطلوب) - مثال: "MATH101"
        /// </summary>
        public string SubjectCode { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة (مطلوب)
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها (اختياري)
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟ (افتراضي: false)
        /// </summary>
        public bool IsOptional { get; set; } = false;
    }

    /// <summary>
    /// أمر تحديث بيانات مادة دراسية - Update Subject Command
    /// يستخدم لتعديل معلومات المادة الدراسية
    /// يرجع SubjectDto عند النجاح
    /// </summary>
    public class UpdateSubjectCommand : IRequest<SubjectDto>
    {
        /// <summary>
        /// المعرف الفريد للمادة (مطلوب)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم المادة
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟
        /// </summary>
        public bool IsOptional { get; set; }
    }

    /// <summary>
    /// أمر حذف مادة دراسية (Soft Delete) - Delete Subject Command
    /// يستخدم للحذف المنطقي للمادة (تعيين IsDeleted = true)
    /// يرجع true عند النجاح، false إذا لم يتم العثور على المادة
    /// </summary>
    public class DeleteSubjectCommand : IRequest<bool>
    {
        /// <summary>
        /// المعرف الفريد للمادة المراد حذفها (مطلوب)
        /// </summary>
        public long Id { get; set; }
    }
}
