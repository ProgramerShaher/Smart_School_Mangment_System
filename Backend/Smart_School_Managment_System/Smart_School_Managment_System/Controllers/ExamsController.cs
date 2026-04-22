using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Exams;
using Smart_School_Managment_System.Application.Queries.Exams;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الامتحانات
    /// </summary>
    [ApiController]
    [Route("api/exams")]
    public class ExamsController : BaseApiController
    {
        public ExamsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// إعداد امتحان جديد
        /// </summary>
        [HttpPost("setup")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [Authorize(Policy = "Exam.Setup")]
        public async Task<IActionResult> SetupExam([FromBody] CreateExamSetupCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(SetupExam), new { id = result.Id }, result);
        }

        /// <summary>
        /// جلب الامتحانات حسب الصف الدراسي
        /// </summary>
        [HttpGet("by-grade/{gradeId}")]
        [ProducesResponseType(200)]
        [Authorize(Policy = "Exam.View")]
        public async Task<IActionResult> GetExamsByGrade(long gradeId, [FromQuery] long? academicYearId, [FromQuery] int? term)
        {
            var query = new GetExamsByGradeQuery 
            { 
                GradeId = gradeId, 
                AcademicYearId = academicYearId,
                Term = term
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
