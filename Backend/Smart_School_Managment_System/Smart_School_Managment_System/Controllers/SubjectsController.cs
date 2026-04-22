using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم المواد الدراسية - Subjects Controller
    /// يوفر endpoints لإدارة المواد الدراسية (CRUD)
    /// Thin Controller: لا يحتوي على منطق عمل، يمرر الطلبات إلى MediatR فقط
    /// </summary>
    [ApiController]
    [Route("api/subjects")]
    public class SubjectsController : BaseApiController
    {
        public SubjectsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع المواد الدراسية مع دعم Pagination والفلترة
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة (الافتراضي: 1)</param>
        /// <param name="pageSize">عدد السجلات في الصفحة (الافتراضي: 10)</param>
        /// <param name="gradeId">فلترة حسب المستوى الدراسي (اختياري)</param>
        /// <param name="isOptional">فلترة حسب نوع المادة (اختياري)</param>
        /// <param name="isActive">فلترة حسب حالة النشاط (اختياري)</param>
        /// <returns>قائمة المواد الدراسية</returns>
        /// <response code="200">تم جلب القائمة بنجاح</response>
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllSubjects(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] long? gradeId = null,
            [FromQuery] bool? isOptional = null,
            [FromQuery] bool? isActive = null)
        {
            var query = new GetAllSubjectsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                GradeId = gradeId,
                IsOptional = isOptional,
                IsActive = isActive
            };

            var subjects = await _mediator.Send(query);
            return Ok(subjects);
        }

        /// <summary>
        /// الحصول على مادة واحدة بالمعرف
        /// </summary>
        /// <param name="id">المعرف الفريد للمادة</param>
        /// <returns>بيانات المادة</returns>
        /// <response code="200">تم العثور على المادة</response>
        /// <response code="404">لم يتم العثور على المادة</response>
        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSubjectById(long id)
        {
            var query = new GetSubjectByIdQuery { Id = id };
            var subject = await _mediator.Send(query);

            if (subject == null)
            {
                return NotFound(new { message = $"لم يتم العثور على المادة بالمعرف {id}" });
            }

            return Ok(subject);
        }

        /// <summary>
        /// إنشاء مادة دراسية جديدة
        /// </summary>
        /// <param name="command">بيانات المادة الجديدة</param>
        /// <returns>بيانات المادة المُنشأة</returns>
        /// <response code="201">تم إنشاء المادة بنجاح</response>
        /// <response code="400">بيانات غير صحيحة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPost]
        // [Authorize(Policy = "Academic.Subject.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var subject = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSubjectById), new { id = subject.Id }, subject);
        }

        /// <summary>
        /// تحديث بيانات مادة دراسية موجودة
        /// </summary>
        /// <param name="id">المعرف الفريد للمادة</param>
        /// <param name="command">البيانات المحدثة</param>
        /// <returns>بيانات المادة المحدثة</returns>
        /// <response code="200">تم التحديث بنجاح</response>
        /// <response code="400">بيانات غير صحيحة أو تعارض في المعرف</response>
        /// <response code="404">لم يتم العثور على المادة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPut("{id}")]
        // [Authorize(Policy = "Academic.Subject.Update")] // ⚠️ معطل للاختبار
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> UpdateSubject(long id, [FromBody] UpdateSubjectCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { message = "تعارض في المعرف بين URL والبيانات المرسلة" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var subject = await _mediator.Send(command);
            return Ok(subject);
        }

        /// <summary>
        /// حذف مادة دراسية (Soft Delete - حذف منطقي)
        /// </summary>
        /// <param name="id">المعرف الفريد للمادة</param>
        /// <returns>لا يوجد محتوى</returns>
        /// <response code="204">تم الحذف بنجاح</response>
        /// <response code="404">لم يتم العثور على المادة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        /// <remarks>
        /// ملاحظة: هذا حذف منطقي (Soft Delete)
        /// السجل لا يُحذف فعلياً من قاعدة البيانات
        /// يتم تعيين IsDeleted = true فقط
        /// </remarks>
        [HttpDelete("{id}")]
        // [Authorize(Policy = "Academic.Subject.Delete")] // ⚠️ معطل للاختبار
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> DeleteSubject(long id)
        {
            var command = new DeleteSubjectCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"لم يتم العثور على المادة بالمعرف {id}" });
            }

            return NoContent();
        }
    }
}
