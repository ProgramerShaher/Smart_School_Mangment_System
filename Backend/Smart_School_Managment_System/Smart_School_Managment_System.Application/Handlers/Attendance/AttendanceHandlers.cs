using MediatR;
using Smart_School_Managment_System.Application.Commands.Attendance;
using Smart_School_Managment_System.Application.Queries.Attendance; // For Query
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Core.Entities.Attendance;
using Smart_School_Managment_System.Core.Entities.Students; // For Student Name
using Smart_School_Managment_System.Core.Interfaces; // For IRepository
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Attendance
{
    public class AttendanceHandlers : 
        IRequestHandler<TakeAttendanceCommand, bool>,
        IRequestHandler<GetStudentAttendanceReportQuery, StudentAttendanceReportDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<StudentAttendance> _attendanceRepository;
        private readonly IRepository<Student> _studentRepository;

        public AttendanceHandlers(IUnitOfWork unitOfWork, 
            IRepository<StudentAttendance> attendanceRepository,
            IRepository<Student> studentRepository)
        {
            _unitOfWork = unitOfWork;
            _attendanceRepository = attendanceRepository;
            _studentRepository = studentRepository;
        }

        // 1. تسجيل الحضور (Take Attendance)
        public async Task<bool> Handle(TakeAttendanceCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.Attendees)
            {
                // التحقق من وجود سجل سابق لنفس اليوم
                var existingRecord = (await _attendanceRepository.GetAllAsync())
                    .FirstOrDefault(a => a.StudentId == item.StudentId && a.Date.Date == request.Date.Date);

                if (existingRecord != null)
                {
                    // تحديث السجل الموجود
                    existingRecord.Status = item.Status;
                    existingRecord.Remarks = item.Remarks;
                    existingRecord.UpdatedAt = DateTime.UtcNow;
                    _attendanceRepository.Update(existingRecord);
                }
                else
                {
                    // إنشاء سجل جديد
                    var newRecord = new StudentAttendance
                    {
                        StudentId = item.StudentId,
                        Date = request.Date,
                        Status = item.Status,
                        Remarks = item.Remarks,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _attendanceRepository.AddAsync(newRecord);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // 2. تقرير الغياب (Attendance Report)
        public async Task<StudentAttendanceReportDto> Handle(GetStudentAttendanceReportQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null) throw new Exception("الطالب غير موجود");

            var allRecords = (await _attendanceRepository.GetAllAsync())
                .Where(a => a.StudentId == request.StudentId)
                .OrderBy(a => a.Date)
                .ToList();

            var totalDays = allRecords.Count;
            var presentDays = allRecords.Count(a => a.Status == "Present" || a.Status == "حاضر");
            var absentDays = allRecords.Count(a => a.Status == "Absent" || a.Status == "غائب");
            var lateDays = allRecords.Count(a => a.Status == "Late" || a.Status == "متأخر");

            return new StudentAttendanceReportDto
            {
                StudentId = student.Id,
                StudentName = $"{student.FirstName} {student.LastName}",
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LateDays = lateDays,
                AttendancePercentage = totalDays > 0 ? ((double)presentDays / totalDays) * 100 : 0,
                DailyRecords = allRecords.Select(a => new AttendanceDto
                {
                    Id = a.Id,
                    StudentId = a.StudentId,
                    StudentName = $"{student.FirstName} {student.LastName}",
                    Date = a.Date,
                    Status = a.Status,
                    Remarks = a.Remarks
                }).ToList()
            };
        }
    }
}
