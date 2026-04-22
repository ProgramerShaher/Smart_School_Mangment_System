using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Exams;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم أنواع الامتحانات
    /// </summary>
    [ApiController]
    [Route("api/exam-types")]
    public class ExamTypesController : BaseApiController
    {
        public ExamTypesController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// إنشاء نوع امتحان جديد
        /// </summary>
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [Authorize(Policy = "Exam.Manage")]
        public async Task<IActionResult> CreateExamType([FromBody] CreateExamTypeCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(CreateExamType), new { id = result.Id }, result);
        }
    }
}
