using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Commands.Attendance
{
    /// <summary>
    /// أمر تسجيل الحضور اليومي
    /// يمكن استخدامه لطالب واحد أو مجموعة
    /// </summary>
    public class TakeAttendanceCommand : IRequest<bool>
    {
        public DateTime Date { get; set; }
        public List<TakeAttendanceDto> Attendees { get; set; }
    }
}
