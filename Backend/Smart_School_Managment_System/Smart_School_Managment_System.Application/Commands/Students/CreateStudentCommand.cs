using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;

namespace Smart_School_Managment_System.Application.Commands.Students
{
    /// <summary>
    /// أمر إنشاء طالب جديد - Create Student Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع StudentDto عند النجاح
    /// </summary>
    public class CreateStudentCommand : IRequest<StudentDto>
    {
        /// <summary>
        /// الاسم الأول للطالب (مطلوب)
        /// </summary>
        public string FirstName { get; set; }

        public string? SecondName { get; set; }

        public string? ThirdName { get; set; }

        public string? FourthName { get; set; }

        /// <summary>
        /// اسم العائلة (مطلوب)
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// تاريخ الميلاد (مطلوب)
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// الجنس: ذكر أو أنثى (مطلوب)
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// رقم الهاتف
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// البريد الإلكتروني
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// العنوان السكني
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// رقم القيد/التسجيل - يجب أن يكون فريداً (مطلوب)
        /// </summary>
        public string AdmissionNumber { get; set; }

        /// <summary>
        /// تاريخ قبول الطالب في المدرسة (مطلوب)
        /// </summary>
        public DateTime AdmissionDate { get; set; }

        /// <summary>
        /// فصيلة الدم (اختياري)
        /// </summary>
        public string? BloodGroup { get; set; }

        /// <summary>
        /// هل لدى الطالب هوية وطنية؟
        /// </summary>
        public bool HasNationalId { get; set; } = false;

        /// <summary>
        /// الرقم الوطني/الهوية (اختياري)
        /// </summary>
        public string? NationalId { get; set; }

        /// <summary>
        /// رقم جواز السفر (اختياري)
        /// </summary>
        public string? PassportNumber { get; set; }

        /// <summary>
        /// رقم شهادة الميلاد (اختياري)
        /// </summary>
        public string? BirthCertificateNumber { get; set; }

        /// <summary>
        /// ملاحظات طبية مهمة (حساسية، أمراض مزمنة، إلخ)
        /// </summary>
        /// <summary>
        /// ملاحظات طبية مهمة (حساسية، أمراض مزمنة، إلخ)
        /// </summary>
        public string? MedicalNotes { get; set; }

        public string? Allergies { get; set; }
        public string? ChronicDiseases { get; set; }
        public string? Medications { get; set; }
        public string? Height { get; set; }
        public string? Weight { get; set; }

        // Previous School
        public string? PreviousSchool { get; set; }
        public string? PreviousGrade { get; set; }

        // Emergency Contact
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelation { get; set; }

        /// <summary>
        /// رابط صورة الطالب (اختياري)
        /// </summary>
        public string? PhotoUrl { get; set; }

        /// <summary>
        /// بيانات ولي الأمر (اختياري)
        /// يتم إنشاء ولي الأمر وربطه بالطالب تلقائياً
        /// </summary>
        public CreateParentDto Parent { get; set; }

        // ═══════════════════════════════════════════════════════
        // Academic Placement - التسكين الأكاديمي
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// السنة الدراسية (مطلوب)
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// الصف الدراسي (للتأكد من التوافق)
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// الشعبة (مطلوب)
        /// </summary>
        public long SectionId { get; set; }

        // ═══════════════════════════════════════════════════════
        // Financial Information - البيانات المالية
        // ═══════════════════════════════════════════════════════

        /// <summary>
        /// خطة الرسوم المالية (مطلوب)
        /// </summary>
        public long FeePlanId { get; set; }
    }
}
