using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [ApiController]
    [Route("api/departments")]
    public class DepartmentsController : BaseApiController
    {
        public DepartmentsController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        [Authorize(Policy = "Department.View")]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllDepartmentsQuery { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Department.View")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _mediator.Send(new GetDepartmentByIdQuery { Id = id });
            return result != null ? Ok(result) : NotFound();
        }

        [HttpPost]
        [Authorize(Policy = "Department.Manage")]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Department.Manage")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateDepartmentCommand command)
        {
            if (id != command.Id) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Department.Manage")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _mediator.Send(new DeleteDepartmentCommand { Id = id });
            return result ? Ok() : NotFound();
        }
    }
}
