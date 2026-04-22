using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Parents;
using Smart_School_Managment_System.Application.Queries.Parents;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم أولياء الأمور - Parents Controller
    /// يوفر endpoints كاملة لإدارة أولياء الأمور
    /// </summary>
    [ApiController]
    [Route("api/parents")]
    public class ParentsController : BaseApiController
    {
        public ParentsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع أولياء الأمور مع Pagination
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Parent.View")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllParents(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] bool? isActive = null)
        {
            var query = new GetAllParentsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                IsActive = isActive
            };
            var parents = await _mediator.Send(query);
            return Ok(parents);
        }

        /// <summary>
        /// الحصول على ولي أمر بالمعرف
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Policy = "Parent.View")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetParentById(long id)
        {
            var query = new GetParentByIdQuery { Id = id };
            var parent = await _mediator.Send(query);
            
            if (parent == null)
                return NotFound(new { message = $"لم يتم العثور على ولي الأمر بالمعرف {id}" });
            
            return Ok(parent);
        }

        /// <summary>
        /// إنشاء ولي أمر جديد
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "Parent.Create")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateParent([FromBody] CreateParentCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var parent = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetParentById), new { id = parent.Id }, parent);
        }

        /// <summary>
        /// تحديث بيانات ولي الأمر
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = "Parent.Update")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateParent(long id, [FromBody] UpdateParentCommand command)
        {
            if (id != command.Id)
                return BadRequest(new { message = "تعارض في المعرف" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var parent = await _mediator.Send(command);
            return Ok(parent);
        }

        /// <summary>
        /// حذف ولي الأمر
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = "Parent.Delete")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteParent(long id)
        {
            var command = new DeleteParentCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound(new { message = $"لم يتم العثور على ولي الأمر بالمعرف {id}" });
            
            return Ok(new { message = "تم حذف ولي الأمر بنجاح" });
        }

        /// <summary>
        /// الحصول على ولي الأمر مع قائمة أبنائه
        /// </summary>
        [HttpGet("{id}/students")]
        [Authorize(Policy = "Parent.View")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetParentStudents(long id)
        {
            var query = new GetParentStudentsQuery { ParentId = id };
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound(new { message = $"لم يتم العثور على ولي الأمر بالمعرف {id}" });
            
            return Ok(result);
        }

        /// <summary>
        /// ربط ولي الأمر بطالب
        /// </summary>
        [HttpPost("{parentId}/students/{studentId}")]
        [Authorize(Policy = "Parent.Update")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> LinkParentToStudent(
            long parentId,
            long studentId,
            [FromBody] LinkParentToStudentCommand command)
        {
            if (parentId != command.ParentId || studentId != command.StudentId)
                return BadRequest(new { message = "تعارض في المعرفات" });

            var result = await _mediator.Send(command);
            
            if (!result)
                return BadRequest(new { message = "فشل ربط ولي الأمر بالطالب" });
            
            return Ok(new { message = "تم ربط ولي الأمر بالطالب بنجاح" });
        }
    }
}
