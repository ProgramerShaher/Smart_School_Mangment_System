using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.StudentPortal;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Application.Queries.StudentPortal;
using Smart_School_Managment_System.Core.Interfaces.Services;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Student Portal Controller - بوابة الطالب
    /// Read-only endpoints for student self-service
    /// </summary>
    [Route("api/student")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentPortalController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;

        public StudentPortalController(
            IMediator mediator,
            ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// Get Student Dashboard
        /// عرض لوحة تحكم الطالب
        /// </summary>
        /// <returns>Dashboard summary with student info and current enrollment</returns>
        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(StudentDashboardDto), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetDashboard()
        {
            var studentId = GetCurrentStudentId();
            if (studentId == 0)
            {
                return Unauthorized(new { message = "غير مصرح لك بالوصول" });
            }

            var query = new GetStudentDashboardQuery { StudentId = studentId };
            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound(new { message = "بيانات الطالب غير موجودة" });
            }

            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// Get Student Grades
        /// عرض درجات الطالب
        /// </summary>
        /// <param name="academicYearId">Optional: filter by academic year</param>
        /// <returns>List of student grades</returns>
        [HttpGet("grades")]
        [ProducesResponseType(typeof(List<StudentGradeDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetGrades([FromQuery] long? academicYearId = null)
        {
            var studentId = GetCurrentStudentId();
            if (studentId == 0)
            {
                return Unauthorized(new { message = "غير مصرح لك بالوصول" });
            }

            var query = new GetStudentGradesQuery 
            { 
                StudentId = studentId,
                AcademicYearId = academicYearId
            };
            var result = await _mediator.Send(query);

            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// Get Student Schedule
        /// عرض الجدول الدراسي الأسبوعي
        /// </summary>
        /// <returns>Weekly timetable</returns>
        [HttpGet("schedule")]
        [ProducesResponseType(typeof(List<StudentScheduleDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetSchedule()
        {
            var studentId = GetCurrentStudentId();
            if (studentId == 0)
            {
                return Unauthorized(new { message = "غير مصرح لك بالوصول" });
            }

            var query = new GetStudentScheduleQuery { StudentId = studentId };
            var result = await _mediator.Send(query);

            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// Get Student Finance Summary
        /// عرض الملخص المالي
        /// </summary>
        /// <returns>Financial summary with fees and payments</returns>
        [HttpGet("finance")]
        [ProducesResponseType(typeof(StudentFinanceDto), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetFinance()
        {
            var studentId = GetCurrentStudentId();
            if (studentId == 0)
            {
                return Unauthorized(new { message = "غير مصرح لك بالوصول" });
            }

            var query = new GetStudentFinanceQuery { StudentId = studentId };
            var result = await _mediator.Send(query);

            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// Get Student Notifications
        /// عرض إشعارات الطالب
        /// </summary>
        /// <param name="onlyUnread">Show only unread notifications</param>
        /// <returns>List of notifications</returns>
        [HttpGet("notifications")]
        [ProducesResponseType(typeof(List<StudentNotificationDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetNotifications([FromQuery] bool onlyUnread = false)
        {
            var studentId = GetCurrentStudentId();
            if (studentId == 0)
            {
                return Unauthorized(new { message = "غير مصرح لك بالوصول" });
            }

            var query = new GetStudentNotificationsQuery 
            { 
                StudentId = studentId,
                OnlyUnread = onlyUnread
            };
            var result = await _mediator.Send(query);

            return Ok(new { success = true, data = result });
        }

        /// <summary>
        /// Extract Student ID from JWT Token
        /// استخراج معرف الطالب من التوكن
        /// </summary>
        private long GetCurrentStudentId()
        {
            // Method 1: Using ICurrentUserService
            var userId = _currentUserService.UserId;
            if (!string.IsNullOrEmpty(userId) && long.TryParse(userId, out long studentId))
            {
                return studentId;
            }

            // Method 2: Fallback - Extract from Claims directly
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && long.TryParse(userIdClaim, out long fallbackId))
            {
                return fallbackId;
            }

            return 0;
        }
    }
}
