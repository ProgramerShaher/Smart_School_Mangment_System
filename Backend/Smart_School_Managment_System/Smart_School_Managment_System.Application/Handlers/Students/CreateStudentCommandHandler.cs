using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج أمر إنشاء طالب جديد - Professional ERP Implementation (Transactional)
    /// Create Student Command Handler with Full Transaction Support
    /// 
    /// Steps:
    /// 1. Check Section Capacity
    /// 2. Generate Admission Number
    /// 3. Create or Reuse Parent
    /// 4. Create Student
    /// 5. Create Enrollment
    /// 6. Apply Fee Plan
    /// </summary>
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateStudentCommandHandler> _logger;

        public CreateStudentCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateStudentCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                _logger.LogInformation("🚀 بدء عملية تسجيل طالب جديد (Transactional): {FirstName} {LastName}",
                    request.FirstName, request.LastName);

                // ═══════════════════════════════════════════════════════
                // Step 1: Validation & Capacity Check (Pre-Checks)
                // ═══════════════════════════════════════════════════════

                // 1.1 Check National ID Uniqueness
                if (!string.IsNullOrEmpty(request.NationalId))
                {
                    var existingStudent = await _unitOfWork.Repository<Student>()
                        .AnyAsync(s => s.NationalId == request.NationalId);
                    
                    if (existingStudent)
                        throw new InvalidOperationException($"رقم الهوية الوطنية {request.NationalId} مسجل لطالب آخر");
                }

                // 1.2 Check Class Capacity & Get/Create Section
                var classRepository = _unitOfWork.Repository<Class>();
                var classEntity = await classRepository.GetByIdAsync(request.SectionId); // Request.SectionId is ClassId

                if (classEntity == null)
                    throw new InvalidOperationException($"الصف الدراسي غير موجود (ID: {request.SectionId}).");

                // Find existing section for this class or create one
                var sectionRepository = _unitOfWork.Repository<Section>();
                var sections = await sectionRepository.FindAsync(s => s.ClassId == classEntity.Id && !s.IsDeleted);
                var section = sections.FirstOrDefault();

                if (section == null)
                {
                    // Create default section for this class
                    section = new Section
                    {
                        SectionName = classEntity.ClassName, // Use class name as section name
                        ClassId = classEntity.Id,
                        Capacity = classEntity.Capacity,
                        RoomNumber = "Default",
                        MaxStudents = classEntity.Capacity,
                        CreatedAt = DateTime.UtcNow,
                        IsActive = true
                    };
                    await sectionRepository.AddAsync(section);
                    await _unitOfWork.SaveChangesAsync(); // Save to generate ID
                    _logger.LogInformation("✅ تم إنشاء شعبة تلقائية للصف: {ClassName}", classEntity.ClassName);
                }

                // Check capacity
                var enrollmentRepository = _unitOfWork.Repository<Enrollment>();
                var currentEnrollments = await enrollmentRepository.FindAsync(e => 
                    e.SectionId == section.Id && 
                    e.Status == EnrollmentStatus.Active && 
                    e.AcademicYearId == request.AcademicYearId);
                
                if (currentEnrollments.Count() >= section.Capacity)
                    throw new InvalidOperationException($"عذراً، الصف {classEntity.ClassName} ممتلئ.");

                // ═══════════════════════════════════════════════════════
                // Step 2: Parent Management (Create or Reuse)
                // ═══════════════════════════════════════════════════════

                Parent parent = null;
                var parentRepository = _unitOfWork.Repository<Parent>();

                // Check if parent exists by National ID
                if (!string.IsNullOrEmpty(request.Parent.NationalId))
                {
                    parent = await parentRepository.SingleOrDefaultAsync(p => p.NationalId == request.Parent.NationalId);
                }

                if (parent == null)
                {
                    // Create new parent
                    parent = _mapper.Map<Parent>(request.Parent);
                    parent.CreatedAt = DateTime.UtcNow;
                    parent.IsActive = true;
                    
                    await parentRepository.AddAsync(parent);
                    await _unitOfWork.SaveChangesAsync(); // Save to get ID
                    _logger.LogInformation("✅ تم إنشاء ملف ولي أمر جديد: {ParentName}", parent.FullQuadName);
                }
                else
                {
                    _logger.LogInformation("ℹ️ تم العثور على ولي أمر مسجل مسبقاً: {ParentName}. سيتم ربطه بالطالب.", parent.FullQuadName);
                }

                // ═══════════════════════════════════════════════════════
                // Step 3: Create Student
                // ═══════════════════════════════════════════════════════

                string admissionNumber;
                if (!string.IsNullOrWhiteSpace(request.AdmissionNumber) && !request.AdmissionNumber.Equals("AUTO", StringComparison.OrdinalIgnoreCase))
                {
                    admissionNumber = request.AdmissionNumber;
                    
                    // Verify uniqueness if manually provided
                     var existingStudent = await _unitOfWork.Repository<Student>()
                        .AnyAsync(s => s.AdmissionNumber == admissionNumber);
                    if (existingStudent)
                        throw new InvalidOperationException($"رقم القيد {admissionNumber} مستخدم بالفعل");
                }
                else
                {
                    admissionNumber = await GenerateAdmissionNumberAsync();
                }
                
                var student = _mapper.Map<Student>(request);
                student.AdmissionNumber = admissionNumber;
                student.Status = StudentStatus.Active; // Set active as we have enrollment
                student.CreatedAt = DateTime.UtcNow;

                // Handle NOT NULL constraints by setting empty strings if null
                student.Allergies = request.Allergies ?? "";
                student.ChronicDiseases = request.ChronicDiseases ?? "";
                student.Medications = request.Medications ?? "";
                student.Height = request.Height ?? "";
                student.Weight = request.Weight ?? "";
                student.PreviousSchool = request.PreviousSchool ?? "";
                student.PreviousGrade = request.PreviousGrade ?? "";
                student.EmergencyContactName = request.EmergencyContactName ?? "";
                student.EmergencyContactPhone = request.EmergencyContactPhone ?? "";
                student.EmergencyContactRelation = request.EmergencyContactRelation ?? "";

                var studentRepository = _unitOfWork.Repository<Student>();
                await studentRepository.AddAsync(student);
                await _unitOfWork.SaveChangesAsync(); // Save to get ID

                _logger.LogInformation("✅ تم إنشاء ملف الطالب: {Name} ({AdmissionNumber})", student.FullQuadName, admissionNumber);

                // ═══════════════════════════════════════════════════════
                // Step 4: Link Student to Parent
                // ═══════════════════════════════════════════════════════

                var studentParent = new StudentParent
                {
                    StudentId = student.Id,
                    ParentId = parent.Id,
                    IsPrimaryContact = request.Parent.IsPrimaryContact,
                    IsEmergencyContact = request.Parent.IsEmergencyContact,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Repository<StudentParent>().AddAsync(studentParent);

                // ═══════════════════════════════════════════════════════
                // Step 5: Create Enrollment (Placement)
                // ═══════════════════════════════════════════════════════

                var enrollment = new Enrollment
                {
                    StudentId = student.Id,
                    SectionId = section.Id, // ⭐ Use the actual Section ID (found or created), NOT the Class ID from request
                    AcademicYearId = request.AcademicYearId,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Pending, // Default to Pending per requirements
                    Notes = $"Initial enrollment via ERP System"
                };

                await enrollmentRepository.AddAsync(enrollment);
                _logger.LogInformation("✅ تم إنشاء طلب التسجيل (قيد المراجعة)");

                // ═══════════════════════════════════════════════════════
                // Step 6: Process Financials (Fee Plan)
                // ═══════════════════════════════════════════════════════

                var feePlanRepository = _unitOfWork.Repository<FeePlan>();
                var feePlan = await feePlanRepository.GetByIdAsync(request.FeePlanId);

                if (feePlan != null)
                {
                    // Fetch Fee Types for this Plan
                    var feeTypeRepository = _unitOfWork.Repository<FeeType>();
                    var planFeeTypes = await feeTypeRepository.FindAsync(ft => ft.FeePlanId == request.FeePlanId);

                    if (planFeeTypes.Any())
                    {
                        var studentFeeRepository = _unitOfWork.Repository<StudentFee>();
                        foreach (var feeType in planFeeTypes)
                        {
                            var studentFee = new StudentFee
                            {
                                StudentId = student.Id,
                                FeeTypeId = feeType.Id,
                                AcademicYearId = request.AcademicYearId,
                                Amount = feeType.Amount,
                                Discount = 0,
                                NetAmount = feeType.Amount,
                                RemainingAmount = feeType.Amount,
                                DueDate = DateTime.UtcNow.AddDays(30), // Default due date logic
                                Status = "Pending",
                                IsPaid = false,
                                CreatedAt = DateTime.UtcNow
                            };
                            await studentFeeRepository.AddAsync(studentFee);
                        }
                        _logger.LogInformation("✅ تم تطبيق الخطة المالية: {PlanName} ({Count} بنود)", feePlan.PlanName, planFeeTypes.Count());
                    }
                }

                // ═══════════════════════════════════════════════════════
                // Step 7: Final Commit
                // ═══════════════════════════════════════════════════════

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("🎉 اكتمل عملية تسجيل الطالب بنجاح!");

                return _mapper.Map<StudentDto>(student);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "❌ فشل تسجيل الطالب. تم التراجع عن كافة التغييرات.");
                throw;
            }
        }

        private async Task<string> GenerateAdmissionNumberAsync()
        {
            var year = DateTime.Now.Year;
            var prefix = $"S-{year}-"; // S-2026-
            
            // Note: Generating strictly sequential numbers correctly in concurrent environment 
            // usually requires a database sequence or lock. 
            // For now, we query the latest student.
            
            var studentRepository = _unitOfWork.Repository<Student>();
            
            // Use simple OrderBy for string if format is consistent, or pull into memory if volume is low.
            // Assuming format S-YYYY-NNNN
            var allStudents = await studentRepository.GetAllAsync();
            
            var lastStudent = allStudents
                .Where(s => s.AdmissionNumber != null && s.AdmissionNumber.StartsWith(prefix))
                .OrderByDescending(s => s.AdmissionNumber)
                .FirstOrDefault();

            int nextNum = 1;
            if (lastStudent != null && lastStudent.AdmissionNumber.Length > prefix.Length)
            {
                var numPart = lastStudent.AdmissionNumber.Substring(prefix.Length);
                if (int.TryParse(numPart, out int lastNum))
                {
                    nextNum = lastNum + 1;
                }
            }

            return $"{prefix}{nextNum:D4}"; // S-2026-0001
        }
    }
}
