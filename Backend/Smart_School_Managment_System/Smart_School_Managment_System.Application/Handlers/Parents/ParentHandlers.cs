using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Parents;
using Smart_School_Managment_System.Application.DTOs.Parents;
using Smart_School_Managment_System.Application.Queries.Parents;
using Smart_School_Managment_System.Core.Common;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Parents
{
    /// <summary>
    /// Handler لإنشاء ولي أمر جديد
    /// </summary>
    public class CreateParentCommandHandler : IRequestHandler<CreateParentCommand, ParentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateParentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ParentDto> Handle(CreateParentCommand request, CancellationToken cancellationToken)
        {
            // التحقق من عدم تكرار البريد الإلكتروني
            var existingParents = await _unitOfWork.Repository<Parent>().GetAllAsync();
            if (existingParents.Any(p => p.Email == request.Email))
                throw new Exception($"البريد الإلكتروني {request.Email} مستخدم بالفعل");

            // التحقق من عدم تكرار الرقم الوطني
            if (existingParents.Any(p => p.NationalId == request.NationalId))
                throw new Exception($"الرقم الوطني {request.NationalId} مستخدم بالفعل");

            var parent = _mapper.Map<Parent>(request);
            parent.CreatedAt = DateTime.UtcNow;
            parent.IsActive = true;

            await _unitOfWork.Repository<Parent>().AddAsync(parent);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ParentDto>(parent);
        }
    }

    /// <summary>
    /// Handler لتحديث بيانات ولي الأمر
    /// </summary>
    public class UpdateParentCommandHandler : IRequestHandler<UpdateParentCommand, ParentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateParentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ParentDto> Handle(UpdateParentCommand request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.Id);
            if (parent == null)
                throw new Exception($"لم يتم العثور على ولي الأمر بالمعرف {request.Id}");

            // التحقق من عدم تكرار البريد الإلكتروني
            var existingParents = await _unitOfWork.Repository<Parent>().GetAllAsync();
            if (existingParents.Any(p => p.Email == request.Email && p.Id != request.Id))
                throw new Exception($"البريد الإلكتروني {request.Email} مستخدم بالفعل");

            _mapper.Map(request, parent);
            parent.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Parent>().Update(parent);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ParentDto>(parent);
        }
    }

    /// <summary>
    /// Handler لحذف ولي الأمر
    /// </summary>
    public class DeleteParentCommandHandler : IRequestHandler<DeleteParentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteParentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteParentCommand request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.Id);
            if (parent == null)
                return false;

            // التحقق من عدم وجود طلاب مرتبطين
            var studentParents = await _unitOfWork.Repository<StudentParent>().GetAllAsync();
            if (studentParents.Any(sp => sp.ParentId == request.Id))
                throw new Exception("لا يمكن حذف ولي الأمر لأنه مرتبط بطلاب");

            _unitOfWork.Repository<Parent>().Delete(parent);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }

    /// <summary>
    /// Handler لربط ولي الأمر بطالب
    /// </summary>
    public class LinkParentToStudentCommandHandler : IRequestHandler<LinkParentToStudentCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public LinkParentToStudentCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(LinkParentToStudentCommand request, CancellationToken cancellationToken)
        {
            // التحقق من وجود ولي الأمر
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.ParentId);
            if (parent == null)
                throw new Exception($"لم يتم العثور على ولي الأمر بالمعرف {request.ParentId}");

            // التحقق من وجود الطالب
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId);
            if (student == null)
                throw new Exception($"لم يتم العثور على الطالب بالمعرف {request.StudentId}");

            // التحقق من عدم وجود ربط مسبق
            var existingLinks = await _unitOfWork.Repository<StudentParent>().GetAllAsync();
            if (existingLinks.Any(sp => sp.ParentId == request.ParentId && sp.StudentId == request.StudentId))
                throw new Exception("ولي الأمر مرتبط بالطالب بالفعل");

            var studentParent = new StudentParent
            {
                ParentId = request.ParentId,
                StudentId = request.StudentId,
                IsPrimaryContact = request.IsPrimaryContact,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<StudentParent>().AddAsync(studentParent);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }

    /// <summary>
    /// Handler للحصول على ولي أمر بالمعرف
    /// </summary>
    public class GetParentByIdQueryHandler : IRequestHandler<GetParentByIdQuery, ParentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetParentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ParentDto> Handle(GetParentByIdQuery request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.Id);
            if (parent == null)
                return null;

            return _mapper.Map<ParentDto>(parent);
        }
    }

    /// <summary>
    /// Handler للحصول على ولي الأمر مع قائمة أبنائه
    /// </summary>
    public class GetParentStudentsQueryHandler : IRequestHandler<GetParentStudentsQuery, ParentStudentsDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetParentStudentsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ParentStudentsDto> Handle(GetParentStudentsQuery request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.ParentId);
            if (parent == null)
                return null;

            var studentParents = await _unitOfWork.Repository<StudentParent>().GetAllAsync();
            var studentIds = studentParents
                .Where(sp => sp.ParentId == request.ParentId)
                .Select(sp => sp.StudentId)
                .ToList();

            var students = new List<ParentStudentInfo>();
            foreach (var studentId in studentIds)
            {
                var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentId);
                if (student == null) continue;

                var enrollment = student.Enrollments?.FirstOrDefault();

                students.Add(new ParentStudentInfo
                {
                    StudentId = studentId,
                    StudentName = student.FullName,
                    StudentNameAr = student.FullName,
                    ClassName = enrollment?.Section?.Class?.ClassName ?? "غير محدد",
                    SectionName = enrollment?.Section?.SectionName ?? "غير محدد",
                    Relationship = parent.Relationship ?? "غير محدد"
                });
            }

            return new ParentStudentsDto
            {
                ParentId = request.ParentId,
                ParentName = parent.FullName,
                PhoneNumber = parent.Phone,
                Email = parent.Email,
                Students = students
            };
        }
    }

    /// <summary>
    /// Handler للحصول على جميع أولياء الأمور (moved from Students folder)
    /// </summary>
    public class GetAllParentsQueryHandler : IRequestHandler<GetAllParentsQuery, PaginatedResult<ParentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllParentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<ParentDto>> Handle(GetAllParentsQuery request, CancellationToken cancellationToken)
        {
            var allParents = await _unitOfWork.Repository<Parent>().GetAllAsync();

            // تطبيق الفلاتر
            var query = allParents.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(p =>
                    p.FirstName.Contains(request.SearchTerm) ||
                    p.LastName.Contains(request.SearchTerm) ||
                    p.Email.Contains(request.SearchTerm) ||
                    p.Phone.Contains(request.SearchTerm));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(p => p.IsActive == request.IsActive.Value);
            }

            var totalCount = query.Count();

            // Pagination
            var parents = query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var parentDtos = _mapper.Map<List<ParentDto>>(parents);

            return new PaginatedResult<ParentDto>
            {
                Items = parentDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
