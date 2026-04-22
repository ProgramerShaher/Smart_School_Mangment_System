using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [ApiController]
    [Route("api/salaries")]
    public class SalariesController : BaseApiController
    {
        public SalariesController(IMediator mediator) : base(mediator) { }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Policy = "Salary.View")]
        public async Task<IActionResult> GetEmployeeSalaryHistory(long employeeId)
        {
            var result = await _mediator.Send(new GetEmployeeSalaryHistoryQuery { EmployeeId = employeeId });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Policy = "Salary.Manage")]
        public async Task<IActionResult> CreateSalary([FromBody] CreateSalaryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Salary.Manage")]
        public async Task<IActionResult> UpdateSalary(long id, [FromBody] UpdateSalaryCommand command)
        {
            if (id != command.Id) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
