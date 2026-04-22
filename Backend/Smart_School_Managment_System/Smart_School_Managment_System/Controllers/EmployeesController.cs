using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : BaseApiController
    {
        public EmployeesController(IMediator mediator) : base(mediator) { }

        [HttpGet]
        [Authorize(Policy = "Employee.View")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] long? departmentId = null)
        {
            var query = new GetAllEmployeesQuery 
            { 
                PageNumber = pageNumber, 
                PageSize = pageSize,
                SearchTerm = searchTerm,
                DepartmentId = departmentId
            };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Employee.View")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _mediator.Send(new GetEmployeeByIdQuery { Id = id });
            return result != null ? Ok(result) : NotFound();
        }

        [HttpGet("department/{departmentId}")]
        [Authorize(Policy = "Employee.View")]
        public async Task<IActionResult> GetByDepartment(long departmentId)
        {
            var result = await _mediator.Send(new GetEmployeesByDepartmentQuery { DepartmentId = departmentId });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Policy = "Employee.Create")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Employee.Update")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateEmployeeCommand command)
        {
            if (id != command.Id) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Employee.Delete")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _mediator.Send(new DeleteEmployeeCommand { Id = id });
            return result ? Ok() : NotFound();
        }
    }
}
