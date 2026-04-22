using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    /// <summary>
    /// أمر إنشاء مرحلة دراسية جديدة - Create Grade Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع GradeDto عند النجاح
    /// </summary>
    public class CreateGradeCommand : IRequest<GradeDto>
    {
        /// <summary>
        /// اسم المرحلة (مطلوب) - مثال: "الصف الأول الابتدائي"
        /// </summary>
        public string GradeName { get; set; }

        /// <summary>
        /// رقم المرحلة (مطلوب) - مثال: 1, 2, 3
        /// </summary>
        public int GradeLevel { get; set; }

        /// <summary>
        /// وصف المرحلة الدراسية (اختياري)
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// أمر إنشاء صف دراسي جديد - Create Class Command
    /// يستخدم لإنشاء صف وربطه بمرحلة دراسية
    /// يرجع ClassDto عند النجاح
    /// </summary>
    public class CreateClassCommand : IRequest<ClassDto>
    {
        /// <summary>
        /// اسم الصف (مطلوب) - مثال: "الصف 1/أ"
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// معرف المرحلة الدراسية (مطلوب)
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// السعة القصوى للصف (مطلوب) - مثال: 30
        /// </summary>
        public int Capacity { get; set; }
    }
}
