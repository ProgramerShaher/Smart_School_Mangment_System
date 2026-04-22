using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Exams;
using Smart_School_Managment_System.Application.Queries.Exams;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم رصد الدرجات
    /// </summary>
    [ApiController]
    [Route("api/grades")]
    public class GradesController : BaseApiController
    {
        public GradesController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع المراحل الدراسية
        /// Get all grade levels
        /// </summary>
        /// <returns>قائمة المراحل الدراسية</returns>
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllGrades()
        {
            var query = new Smart_School_Managment_System.Application.Queries.Academic.GetAllGradesQuery();
            var grades = await _mediator.Send(query);
            return Ok(grades);
        }

        /// <summary>
        /// رصد درجات فصل كامل دفعة واحدة
        /// </summary>
        [HttpPost("bulk-entry")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [Authorize(Policy = "Grade.Entry")]
        public async Task<IActionResult> BulkGradeEntry([FromBody] BulkGradeEntryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "تم رصد الدرجات بنجاح" });
        }

        /// <summary>
        /// جلب قائمة رصد الدرجات للمراجعة
        /// </summary>
        [HttpGet("exam/{examId}/section/{sectionId}")]
        [ProducesResponseType(200)]
        [Authorize(Policy = "Grade.View")]
        public async Task<IActionResult> GetGradesByExamAndSection(long examId, long sectionId)
        {
            var query = new GetGradesByExamAndSectionQuery { ExamId = examId, SectionId = sectionId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// تحديث جماعي لدرجات الطلاب
        /// </summary>
        [HttpPut("update-bulk")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        // [Authorize(Policy = "Grade.Update")]
        public async Task<IActionResult> UpdateBulkGrades([FromBody] UpdateBulkGradesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { success = result, message = "تم تحديث الدرجات بنجاح" });
        }

        // ==========================================
        // Grade Level Management (Added for complete flow)
        // ==========================================

        /// <summary>
        /// إنشاء مرحلة دراسية جديدة - Create Grade Level
        /// </summary>
        [HttpPost("level")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        // [Authorize(Policy = "Academic.Grade.Create")] // ⚠️ معطل للاختبار
        public async Task<IActionResult> CreateGrade([FromBody] Smart_School_Managment_System.Application.Commands.Academic.CreateGradeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// حذف مرحلة دراسية - Delete Grade Level
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        // [Authorize(Policy = "Academic.Grade.Create")] // ⚠️ معطل للاختبار
        public async Task<IActionResult> DeleteGrade(long id)
        {
            var command = new Smart_School_Managment_System.Application.Commands.Academic.DeleteGradeCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"لم يتم العثور على المرحلة بالمعرف {id}" });
            }

            return NoContent();
        }
    }
}
