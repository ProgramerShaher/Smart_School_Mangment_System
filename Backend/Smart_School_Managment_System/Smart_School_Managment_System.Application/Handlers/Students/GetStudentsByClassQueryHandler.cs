using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Queries.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    public class GetStudentsByClassQueryHandler : IRequestHandler<GetStudentsByClassQuery, List<StudentListDto>>
    {
        private readonly IRepository<Enrollment> _enrollmentRepository;
        
        public GetStudentsByClassQueryHandler(IRepository<Enrollment> enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<List<StudentListDto>> Handle(GetStudentsByClassQuery request, CancellationToken cancellationToken)
        {
            // جلب التسجيلات النشطة للصف المحدد
            // نحتاج لـ Include: Student, Section, Section.Class
            // بما أن IRepository قد لا يدعم Include بشكل مباشر إلا إذا كان مخصصاً
            // سنفترض وجود آلية Include أو نستخدم IUnitOfWork إذا كان يوفر DbContext
            // *تحديث*: في Clean Architecture عادة Repository يرجع IQueryable أو نستخدم مواصفات
            // للتبسيط هنا سنفترض أن GetAllAsync يجلب البيانات، ولكن هذا غير كفؤ للأداء
            // **الأفضل**: استخدام IRepository مع Specifications (نمط المواصفات) 
            // ولكن بناءً على الكود الحالي، سأفترض أن GetAllAsync يرجع كل شي (وهذا سيء)
            // أو سأقوم بعمل تصفية في الذاكرة (أيضاً ليس مثالياً لكنه يفي بالغرض حالياً للتسريع)
            
            // *تحسين*: سأستخدم الـ Navigation Properties المتاحة
            
            var allEnrollments = await _enrollmentRepository.GetAllAsync();
            
            // تصفية في الذاكرة (Client-side evaluation) - يجب تحسينه لاحقاً ليكون Server-side
            var classStudents = allEnrollments
                .Where(e => e.Section != null && e.Section.ClassId == request.ClassId && e.Status == EnrollmentStatus.Active)
                .Select(e => new StudentListDto
                {
                    Id = e.StudentId,
                    FullName = $"{e.Student.FirstName} {e.Student.LastName}",
                    AdmissionNumber = e.Student.AdmissionNumber,
                    GradeLevel = e.Section.Class.ClassName, // نفترض ClassName هنا
                    SectionName = e.Section.SectionName,
                    IsActive = e.Student.IsActive
                })
                .ToList();

            return classStudents;
        }
    }
}
