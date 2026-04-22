using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم رسوم الطلاب - Student Fees Controller
    /// يوفر endpoints لإدارة رسوم الطلاب مع عمليات جماعية
    /// </summary>
    [ApiController]
    [Route("api/student-fees")]
    public class StudentFeesController : BaseApiController
    {
        public StudentFeesController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على رسوم طالب معين
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Policy = "Fee.View")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetStudentFees(
            long studentId,
            [FromQuery] long? academicYearId = null,
            [FromQuery] bool? isPaid = null)
        {
            var query = new GetStudentFeesQuery
            {
                StudentId = studentId,
                AcademicYearId = academicYearId,
                IsPaid = isPaid
            };
            var fees = await _mediator.Send(query);
            return Ok(fees);
        }

        /// <summary>
        /// الحصول على الرسوم المتأخرة
        /// </summary>
        [HttpGet("outstanding")]
        [Authorize(Policy = "Reports.Financial")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetOutstandingFees(
            [FromQuery] long? academicYearId = null,
            [FromQuery] long? gradeId = null,
            [FromQuery] int? minDaysOverdue = null)
        {
            var query = new GetOutstandingFeesQuery
            {
                AcademicYearId = academicYearId,
                GradeId = gradeId,
                MinDaysOverdue = minDaysOverdue
            };
            var report = await _mediator.Send(query);
            return Ok(report);
        }

        /// <summary>
        /// تخصيص رسوم لطالب واحد
        /// </summary>
        [HttpPost("assign")]
        [Authorize(Policy = "Fee.Assign")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AssignFeeToStudent([FromBody] AssignFeeToStudentCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var fee = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetStudentFees), new { studentId = fee.StudentId }, fee);
        }

        /// <summary>
        /// تخصيص رسوم لصف دراسي كامل ⭐ BULK OPERATION
        /// </summary>
        [HttpPost("assign-to-grade")]
        [Authorize(Policy = "Fee.Assign")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AssignFeeToGrade([FromBody] AssignFeeToGradeCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// تطبيق خصم على رسوم الطالب
        /// </summary>
        [HttpPut("{id}/discount")]
        [Authorize(Policy = "Fee.Manage")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ApplyDiscount(long id, [FromBody] ApplyDiscountCommand command)
        {
            if (id != command.StudentFeeId)
                return BadRequest(new { message = "تعارض في المعرف" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var fee = await _mediator.Send(command);
            return Ok(fee);
        }

        /// <summary>
        /// الحصول على الملخص المالي لولي الأمر ⭐
        /// </summary>
        [HttpGet("parent/{parentId}/summary")]
        [Authorize(Policy = "Reports.Financial")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetParentFinancialSummary(
            long parentId,
            [FromQuery] long? academicYearId = null)
        {
            var query = new GetParentFinancialSummaryQuery
            {
                ParentId = parentId,
                AcademicYearId = academicYearId
            };
            var summary = await _mediator.Send(query);
            return Ok(summary);
        }
    }
}
