using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Attendance;
using Smart_School_Managment_System.Application.Queries.Attendance;
using System.Threading.Tasks;

// باستخدام تعليقات باللغة العربية

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الحضور والغياب - Attendance Controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // تم التفعيل
    public class AttendanceController : BaseApiController
    {
        public AttendanceController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// تسجيل الحضور (تحضير) لمجموعة طلاب أو طالب واحد
        /// </summary>
        /// <param name="command">بيانات الحضور (التاريخ وقائمة الطلاب)</param>
        /// <returns>نتيجة العملية</returns>
        /// <response code="200">تم تسجيل الحضور بنجاح</response>
        [HttpPost("take")]
        [Authorize(Policy = "Attendance.Take")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> TakeAttendance([FromBody] TakeAttendanceCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "تم حفظ سجل الحضور بنجاح" });
        }

        /// <summary>
        /// تقرير الحضور والغياب لطالب محدد
        /// </summary>
        /// <param name="studentId">معرف الطالب</param>
        /// <returns>تقرير مفصل يشمل عدد أيام الحضور والغياب والسجلات</returns>
        /// <response code="200">تم جلب التقرير بنجاح</response>
        [HttpGet("report/{studentId}")]
        [Authorize(Policy = "Attendance.View")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetStudentReport(long studentId)
        {
            var query = new GetStudentAttendanceReportQuery { StudentId = studentId };
            var report = await _mediator.Send(query);
            return Ok(report);
        }
    }
}
