using MediatR;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Entities.Academic; // For Section
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using Smart_School_Managment_System.Core.Enums; // For Count()

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    public class EnrollmentHandlers : 
        IRequestHandler<EnrollStudentInClassCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Enrollment> _enrollmentRepository;
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Section> _sectionRepository;

        public EnrollmentHandlers(IUnitOfWork unitOfWork, 
            IRepository<Enrollment> enrollmentRepository,
            IRepository<Student> studentRepository,
            IRepository<Section> sectionRepository)
        {
            _unitOfWork = unitOfWork;
            _enrollmentRepository = enrollmentRepository;
            _studentRepository = studentRepository;
            _sectionRepository = sectionRepository;
        }

        /// <summary>
        /// معالجة طلب تسجيل طالب في شعبة
        /// القواعد:
        /// 1. التحقق من وجود الطالب وأنه نشط (IsActive)
        /// 2. التحقق من وجود الشعبة
        /// 3. التحقق من سعة الشعبة (MaxStudents)
        /// 4. التحقق من عدم تكرار التسجيل في نفس السنة
        /// </summary>
        public async Task<long> Handle(EnrollStudentInClassCommand request, CancellationToken cancellationToken)
        {
            // 1. التحقق من الطالب
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                throw new Exception($"الطالب برقم {request.StudentId} غير موجود.");
            
            if (!student.IsActive)
                throw new Exception("لا يمكن تسجيل طالب غير نشط (Inactive).");

            // 2. التحقق من الشعبة وسعتها
            // نحتاج لجلب الشعبة مع التسجيلات الحالية للتحقق من السعة
            // سنستخدم GetByIdAsync ثم استعلام منفصل للعدد، أو استعلام مخصص
            var section = await _sectionRepository.GetByIdAsync(request.SectionId);
            if (section == null)
                throw new Exception($"الشعبة برقم {request.SectionId} غير موجودة.");

            // حساب عدد الطلاب الحاليين في الشعبة
            var currentEnrollmentsCount = (await _enrollmentRepository.GetAllAsync())
                .Count(e => e.SectionId == request.SectionId && e.AcademicYearId == request.AcademicYearId && e.Status == EnrollmentStatus.Active);

            if (currentEnrollmentsCount >= section.MaxStudents)
            {
                throw new Exception($"عذراً، الشعبة ممتلئة. السعة القصوى: {section.MaxStudents}");
            }

            // 3. التحقق من عدم التكرار (طالب مسجل في نفس الشعبة ونفس السنة)
            var existingEnrollment = (await _enrollmentRepository.GetAllAsync())
                .Any(e => e.StudentId == request.StudentId && e.AcademicYearId == request.AcademicYearId && e.Status == EnrollmentStatus.Active);
            
            if (existingEnrollment)
            {
                throw new Exception("الطالب مسجل بالفعل في هذه السنة الدراسية.");
            }

            // 4. إنشاء التسجيل
            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                SectionId = request.SectionId,
                AcademicYearId = request.AcademicYearId,
                EnrollmentDate = DateTime.UtcNow,
                Status = EnrollmentStatus.Active,
                IsActive = true
            };

            await _enrollmentRepository.AddAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return enrollment.Id;
        }
    }
}
