using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Queries.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج استعلام الحصول على طالب بالمعرف - Get Student By Id Query Handler
    /// يستخدم IUnitOfWork للوصول إلى Repository
    /// يطبق Global Query Filter تلقائياً (IsDeleted == false)
    /// يستخدم AutoMapper لتحويل Entity إلى DTO
    /// </summary>
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStudentByIdQueryHandler> _logger;

        public GetStudentByIdQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetStudentByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// معالجة استعلام الحصول على طالب بالمعرف
        /// 
        /// آلية العمل:
        /// 1. تسجيل بداية العملية
        /// 2. البحث عن الطالب في قاعدة البيانات
        /// 3. التحقق من وجود الطالب
        /// 4. تحويل Entity إلى DTO باستخدام AutoMapper
        /// 5. تسجيل نجاح العملية
        /// 6. إرجاع StudentDto أو null
        /// 
        /// ملاحظة: Global Query Filter يطبق تلقائياً (IsDeleted == false)
        /// </summary>
        public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. تسجيل بداية العملية
                _logger.LogInformation("بدء عملية جلب بيانات الطالب. المعرف: {StudentId}", request.Id);

                // 2. البحث عن الطالب
                var repository = _unitOfWork.Repository<Student>();
                var student = await repository.GetByIdAsync(request.Id);

                // 3. التحقق من وجود الطالب
                if (student == null)
                {
                    _logger.LogWarning("لم يتم العثور على الطالب. المعرف: {StudentId}", request.Id);
                    return null;
                }

                // 4. تحويل Entity إلى DTO
                var studentDto = _mapper.Map<StudentDto>(student);

                // 5. تسجيل نجاح العملية
                _logger.LogInformation("تم جلب بيانات الطالب بنجاح. المعرف: {StudentId}, الاسم: {FullName}", 
                    student.Id, student.FullName);

                // 6. إرجاع النتيجة
                return studentDto;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                _logger.LogError(ex, "خطأ أثناء جلب بيانات الطالب. المعرف: {StudentId}", request.Id);
                throw;
            }
        }
    }
}
