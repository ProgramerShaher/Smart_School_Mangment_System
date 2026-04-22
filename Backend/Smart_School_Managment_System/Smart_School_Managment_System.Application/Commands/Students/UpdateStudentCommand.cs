using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;

namespace Smart_School_Managment_System.Application.Commands.Students
{
    /// <summary>
    /// أمر تحديث بيانات طالب موجود - Update Student Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع StudentDto المحدث عند النجاح
    /// </summary>
    public class UpdateStudentCommand : IRequest<StudentDto>
    {
        /// <summary>
        /// المعرف الفريد للطالب (مطلوب)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// الاسم الأول للطالب
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// اسم العائلة
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// تاريخ الميلاد
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// الجنس: ذكر أو أنثى
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// رقم الهاتف
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// البريد الإلكتروني
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// العنوان السكني
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// فصيلة الدم
        /// </summary>
        public string BloodGroup { get; set; }

        /// <summary>
        /// ملاحظات طبية مهمة
        /// </summary>
        public string MedicalNotes { get; set; }

        /// <summary>
        /// رابط صورة الطالب
        /// </summary>
        public string PhotoUrl { get; set; }
    }
}
