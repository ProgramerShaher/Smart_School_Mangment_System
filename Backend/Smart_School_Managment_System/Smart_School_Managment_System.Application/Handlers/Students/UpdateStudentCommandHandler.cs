using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج أمر تحديث بيانات طالب - Update Student Command Handler
    /// يتحقق من وجود الطالب قبل التحديث
    /// يحدث الحقول المسموح بتعديلها فقط
    /// UpdatedAt يتم تحديثه تلقائياً في DbContext
    /// </summary>
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateStudentCommandHandler> _logger;

        public UpdateStudentCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateStudentCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// معالجة أمر تحديث بيانات طالب
        /// 
        /// آلية العمل:
        /// 1. تسجيل بداية العملية
        /// 2. البحث عن الطالب في قاعدة البيانات
        /// 3. التحقق من وجود الطالب
        /// 4. تحديث الحقول المسموح بتعديلها
        /// 5. حفظ التغييرات (UpdatedAt يتم تحديثه تلقائياً)
        /// 6. تحويل Entity المحدث إلى DTO
        /// 7. تسجيل نجاح العملية
        /// 8. إرجاع StudentDto المحدث
        /// </summary>
        public async Task<StudentDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. تسجيل بداية العملية
                _logger.LogInformation("بدء عملية تحديث بيانات الطالب. المعرف: {StudentId}", request.Id);

                // 2. البحث عن الطالب
                var repository = _unitOfWork.Repository<Student>();
                var student = await repository.GetByIdAsync(request.Id);

                // 3. التحقق من وجود الطالب
                if (student == null)
                {
                    _logger.LogWarning("لم يتم العثور على الطالب. المعرف: {StudentId}", request.Id);
                    throw new Exception($"Student with ID {request.Id} not found");
                }

                // 4. تحديث الحقول المسموح بتعديلها
                student.FirstName = request.FirstName;
                student.LastName = request.LastName;
                student.DateOfBirth = request.DateOfBirth;
                student.Gender = request.Gender;
                student.Phone = request.Phone;
                student.Email = request.Email;
                student.Address = request.Address;
                student.BloodGroup = request.BloodGroup;
                student.MedicalNotes = request.MedicalNotes;
                student.PhotoUrl = request.PhotoUrl;

                // 5. حفظ التغييرات (UpdatedAt يتم تحديثه تلقائياً في DbContext)
                repository.Update(student);
                await _unitOfWork.SaveChangesAsync();

                // 6. تحويل Entity إلى DTO
                var studentDto = _mapper.Map<StudentDto>(student);

                // 7. تسجيل نجاح العملية
                _logger.LogInformation("تم تحديث بيانات الطالب بنجاح. المعرف: {StudentId}, الاسم: {FullName}", 
                    student.Id, student.FullName);

                // 8. إرجاع النتيجة
                return studentDto;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                _logger.LogError(ex, "خطأ أثناء تحديث بيانات الطالب. المعرف: {StudentId}", request.Id);
                throw;
            }
        }
    }
}
