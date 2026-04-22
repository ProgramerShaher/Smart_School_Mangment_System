using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الجداول الدراسية - Timetable Controller
    /// يوفر endpoints لإدارة الجداول الدراسية والحصص
    /// Thin Controller: لا يحتوي على منطق عمل، يمرر الطلبات إلى MediatR فقط
    /// </summary>
    [ApiController]
    [Route("api/timetable")]
    public class TimetableController : BaseApiController
    {
        public TimetableController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// إنشاء جدول دراسي جديد لشعبة/صف
        /// </summary>
        /// <param name="command">بيانات الجدول الدراسي الجديد</param>
        /// <returns>بيانات الجدول المُنشأ</returns>
        /// <response code="201">تم إنشاء الجدول بنجاح</response>
        /// <response code="400">بيانات غير صحيحة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPost]
        // [Authorize(Policy = "Academic.Timetable.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> CreateTimetable([FromBody] CreateTimetableCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var timetable = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTimetableByClass), new { classId = timetable.SectionId }, timetable);
        }

        /// <summary>
        /// إضافة حصة دراسية إلى الجدول
        /// </summary>
        /// <param name="command">بيانات الحصة الدراسية الجديدة</param>
        /// <returns>بيانات الحصة المُنشأة</returns>
        /// <response code="201">تم إنشاء الحصة بنجاح</response>
        /// <response code="400">بيانات غير صحيحة أو تعارض في جدول المعلم</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        /// <remarks>
        /// ملاحظة: يتم التحقق تلقائياً من عدم تداخل حصص المعلم
        /// في حالة وجود تعارض، سيتم إرجاع خطأ 400
        /// </remarks>
        [HttpPost("period")]
        // [Authorize(Policy = "Academic.Timetable.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> CreateTimetablePeriod([FromBody] CreateTimetablePeriodCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var period = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTimetableByClass), new { classId = period.Id }, period);
        }

        /// <summary>
        /// الحصول على الجدول الدراسي لصف/شعبة معينة
        /// </summary>
        /// <param name="classId">المعرف الفريد للصف/الشعبة</param>
        /// <param name="academicYearId">معرف السنة الدراسية (اختياري - افتراضي: السنة الحالية)</param>
        /// <param name="semester">الفصل الدراسي (اختياري - افتراضي: الفصل الحالي)</param>
        /// <returns>الجدول الدراسي مع جميع الحصص</returns>
        /// <response code="200">تم جلب الجدول بنجاح</response>
        /// <response code="404">لم يتم العثور على جدول للصف المحدد</response>
        [HttpGet("class/{classId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetTimetableByClass(
            long classId,
            [FromQuery] long? academicYearId = null,
            [FromQuery] string semester = null)
        {
            var query = new GetTimetableByClassQuery
            {
                ClassId = classId,
                AcademicYearId = academicYearId,
                Semester = semester
            };

            var timetable = await _mediator.Send(query);

            if (timetable == null)
            {
                return NotFound(new { message = $"لم يتم العثور على جدول دراسي للصف {classId}" });
            }

            return Ok(timetable);
        }

        /// <summary>
        /// الحصول على الجدول الدراسي لمعلم معين
        /// </summary>
        /// <param name="teacherId">المعرف الفريد للمعلم</param>
        /// <param name="academicYearId">معرف السنة الدراسية (اختياري - افتراضي: السنة الحالية)</param>
        /// <param name="semester">الفصل الدراسي (اختياري - افتراضي: الفصل الحالي)</param>
        /// <param name="dayOfWeek">اليوم (اختياري - افتراضي: جميع الأيام)</param>
        /// <returns>قائمة حصص المعلم</returns>
        /// <response code="200">تم جلب الجدول بنجاح</response>
        [HttpGet("teacher/{teacherId}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetTimetableByTeacher(
            long teacherId,
            [FromQuery] long? academicYearId = null,
            [FromQuery] string semester = null,
            [FromQuery] string dayOfWeek = null)
        {
            var query = new GetTimetableByTeacherQuery
            {
                TeacherId = teacherId,
                AcademicYearId = academicYearId,
                Semester = semester,
                DayOfWeek = dayOfWeek
            };

            var periods = await _mediator.Send(query);
            return Ok(periods);
        }
    }
}
