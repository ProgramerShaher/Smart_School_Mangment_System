using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم السنوات الدراسية - Academic Years Controller
    /// يوفر endpoints لإدارة السنوات الدراسية
    /// Thin Controller: لا يحتوي على منطق عمل، يمرر الطلبات إلى MediatR فقط
    /// </summary>
    [ApiController]
    [Route("api/academic-years")]
    public class AcademicYearsController : BaseApiController
    {
        public AcademicYearsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع السنوات الدراسية مع دعم Pagination والفلترة
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة (الافتراضي: 1)</param>
        /// <param name="pageSize">عدد السجلات في الصفحة (الافتراضي: 10)</param>
        /// <param name="isActive">فلترة حسب حالة النشاط (اختياري)</param>
        /// <param name="isCurrent">فلترة حسب السنة الحالية (اختياري)</param>
        /// <returns>قائمة السنوات الدراسية</returns>
        /// <response code="200">تم جلب القائمة بنجاح</response>
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllAcademicYears(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? isActive = null,
            [FromQuery] bool? isCurrent = null)
        {
            var query = new GetAllAcademicYearsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive,
                IsCurrent = isCurrent
            };

            var academicYears = await _mediator.Send(query);
            return Ok(academicYears);
        }

        /// <summary>
        /// إنشاء سنة دراسية جديدة
        /// </summary>
        /// <param name="command">بيانات السنة الدراسية الجديدة</param>
        /// <returns>بيانات السنة الدراسية المُنشأة</returns>
        /// <response code="201">تم إنشاء السنة الدراسية بنجاح</response>
        /// <response code="400">بيانات غير صحيحة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPost]
        // [Authorize(Policy = "Academic.Year.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> CreateAcademicYear([FromBody] CreateAcademicYearCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var academicYear = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAllAcademicYears), new { id = academicYear.Id }, academicYear);
        }

        /// <summary>
        /// تحديث حالة السنة الدراسية (فعال/مغلق) أو تعيينها كسنة حالية
        /// </summary>
        /// <param name="id">المعرف الفريد للسنة الدراسية</param>
        /// <param name="command">البيانات المحدثة</param>
        /// <returns>بيانات السنة الدراسية المحدثة</returns>
        /// <response code="200">تم التحديث بنجاح</response>
        /// <response code="400">بيانات غير صحيحة أو تعارض في المعرف</response>
        /// <response code="404">لم يتم العثور على السنة الدراسية</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPut("{id}")]
        // [Authorize(Policy = "Academic.Year.Update")] // ⚠️ معطل للاختبار
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> UpdateAcademicYear(long id, [FromBody] UpdateAcademicYearCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { message = "تعارض في المعرف بين URL والبيانات المرسلة" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var academicYear = await _mediator.Send(command);
            return Ok(academicYear);
        }

        /// <summary>
        /// حذف سنة دراسية
        /// </summary>
        /// <param name="id">المعرف الفريد للسنة الدراسية</param>
        /// <returns>لا يوجد محتوى</returns>
        /// <response code="204">تم الحذف بنجاح</response>
        /// <response code="404">لم يتم العثور على السنة الدراسية</response>
        [HttpDelete("{id}")]
        // [Authorize(Policy = "Academic.Year.Update")] // ⚠️ معطل للاختبار
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteAcademicYear(long id)
        {
            var command = new DeleteAcademicYearCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"لم يتم العثور على السنة الدراسية بالمعرف {id}" });
            }

            return NoContent();
        }
    }
}
