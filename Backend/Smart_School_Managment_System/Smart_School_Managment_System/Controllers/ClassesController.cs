using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الصفوف الدراسية - Classes Controller
    /// يوفر endpoints لإدارة الصفوف الدراسية
    /// Thin Controller: لا يحتوي على منطق عمل، يمرر الطلبات إلى MediatR فقط
    /// </summary>
    [ApiController]
    [Route("api/classes")]
    public class ClassesController : BaseApiController
    {
        public ClassesController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع الصفوف الدراسية مع دعم Pagination
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة (الافتراضي: 1)</param>
        /// <param name="pageSize">عدد السجلات في الصفحة (الافتراضي: 10)</param>
        /// <param name="isActive">فلترة حسب حالة النشاط (اختياري)</param>
        /// <returns>قائمة الصفوف الدراسية</returns>
        /// <response code="200">تم جلب القائمة بنجاح</response>
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllClasses(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? isActive = null)
        {
            var query = new GetAllClassesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive
            };

            var classes = await _mediator.Send(query);
            return Ok(classes);
        }

        /// <summary>
        /// الحصول على الصفوف التابعة لمرحلة دراسية معينة
        /// </summary>
        /// <param name="gradeId">المعرف الفريد للمرحلة الدراسية</param>
        /// <param name="isActive">فلترة حسب حالة النشاط (اختياري)</param>
        /// <returns>قائمة الصفوف التابعة للمرحلة</returns>
        /// <response code="200">تم جلب القائمة بنجاح</response>
        [HttpGet("by-grade/{gradeId}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetClassesByGrade(long gradeId, [FromQuery] bool? isActive = null)
        {
            var query = new GetClassesByGradeQuery
            {
                GradeId = gradeId,
                IsActive = isActive
            };

            var classes = await _mediator.Send(query);
            return Ok(classes);
        }

        /// <summary>
        /// إنشاء صف دراسي جديد
        /// </summary>
        /// <param name="command">بيانات الصف الجديد</param>
        /// <returns>بيانات الصف المُنشأ</returns>
        /// <response code="201">تم إنشاء الصف بنجاح</response>
        /// <response code="400">بيانات غير صحيحة</response>
        /// <response code="401">غير مصرح - يتطلب تسجيل دخول</response>
        /// <response code="403">ممنوع - لا تملك الصلاحية</response>
        [HttpPost]
        // [Authorize(Policy = "Academic.Class.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var classEntity = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAllClasses), new { id = classEntity.Id }, classEntity);
        }

        /// <summary>
        /// تحديث صف دراسي
        /// </summary>
        [HttpPut("{id}")]
        // [Authorize(Policy = "Academic.Class.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateClass(long id, [FromBody] UpdateClassCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { message = "تعارض في المعرف" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var classEntity = await _mediator.Send(command);
            return Ok(classEntity);
        }

        /// <summary>
        /// حذف صف دراسي
        /// </summary>
        [HttpDelete("{id}")]
        // [Authorize(Policy = "Academic.Class.Create")] // ⚠️ معطل للاختبار
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteClass(long id)
        {
            var command = new DeleteClassCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"لم يتم العثور على الصف بالمعرف {id}" });
            }

            return NoContent();
        }
    }
}
