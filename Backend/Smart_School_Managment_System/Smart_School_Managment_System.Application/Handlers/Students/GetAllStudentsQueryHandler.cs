using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Queries.Students;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Students
{
    /// <summary>
    /// معالج استعلام الحصول على قائمة الطلاب - Get All Students Query Handler
    /// يدعم Pagination لتحسين الأداء
    /// يطبق Global Query Filter تلقائياً (IsDeleted == false)
    /// يستخدم AutoMapper لتحويل Entities إلى DTOs
    /// </summary>
    public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, List<StudentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllStudentsQueryHandler> _logger;

        public GetAllStudentsQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllStudentsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// معالجة استعلام الحصول على قائمة الطلاب
        /// 
        /// آلية العمل:
        /// 1. تسجيل بداية العملية
        /// 2. جلب جميع الطلاب من قاعدة البيانات
        /// 3. تطبيق Pagination (Skip & Take)
        /// 4. تحويل Entities إلى DTOs باستخدام AutoMapper
        /// 5. تسجيل نجاح العملية
        /// 6. إرجاع قائمة StudentDto
        /// 
        /// ملاحظات:
        /// - Global Query Filter يطبق تلقائياً (IsDeleted == false)
        /// - Pagination يحسن الأداء عند وجود عدد كبير من الطلاب
        /// </summary>
        public async Task<List<StudentDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. تسجيل بداية العملية
                _logger.LogInformation("بدء عملية جلب قائمة الطلاب. الصفحة: {PageNumber}, الحجم: {PageSize}", 
                    request.PageNumber, request.PageSize);

                // 2. جلب جميع الطلاب (Global Query Filter يطبق تلقائياً)
                var repository = _unitOfWork.Repository<Student>();
                var allStudents = await repository.GetAllAsync();

                // 3. تطبيق Pagination
                var students = allStudents
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                // 4. تحويل Entities إلى DTOs
                var studentDtos = _mapper.Map<List<StudentDto>>(students);

                // 5. تسجيل نجاح العملية
                _logger.LogInformation("تم جلب قائمة الطلاب بنجاح. العدد: {Count}, الصفحة: {PageNumber}", 
                    studentDtos.Count, request.PageNumber);

                // 6. إرجاع النتيجة
                return studentDtos;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ
                _logger.LogError(ex, "خطأ أثناء جلب قائمة الطلاب. الصفحة: {PageNumber}", request.PageNumber);
                throw;
            }
        }
    }
}
