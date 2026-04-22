using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Leaves Controller - الإجازات
    /// </summary>
    [ApiController]
    [Route("api/leaves")]
    public class LeavesController : BaseApiController
    {
        public LeavesController(IMediator mediator) : base(mediator) { }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Policy = "Leave.View")]
        public async Task<IActionResult> GetEmployeeLeaves(long employeeId, [FromQuery] int? year = null)
        {
            var result = await _mediator.Send(new GetEmployeeLeavesQuery { EmployeeId = employeeId, Year = year });
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Policy = "Leave.Request")]
        public async Task<IActionResult> RequestLeave([FromBody] CreateLeaveRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetEmployeeLeaves), new { employeeId = result.EmployeeId }, result);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Policy = "Leave.Approve")]
        public async Task<IActionResult> ApproveLeave(long id, [FromBody] ApproveLeaveCommand command)
        {
            if (id != command.LeaveId) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}/reject")]
        [Authorize(Policy = "Leave.Approve")]
        public async Task<IActionResult> RejectLeave(long id, [FromBody] RejectLeaveCommand command)
        {
            if (id != command.LeaveId) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("balance/{employeeId}")]
        [Authorize(Policy = "Leave.View")]
        public async Task<IActionResult> GetLeaveBalance(long employeeId, [FromQuery] int year)
        {
            var result = await _mediator.Send(new GetLeaveBalanceQuery { EmployeeId = employeeId, Year = year });
            return Ok(result);
        }
    }
}
