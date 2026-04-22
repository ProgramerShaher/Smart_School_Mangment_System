using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Employee Attendance Controller - حضور الموظفين
    /// </summary>
    [ApiController]
    [Route("api/employee-attendance")]
    public class EmployeeAttendanceController : BaseApiController
    {
        public EmployeeAttendanceController(IMediator mediator) : base(mediator) { }

        [HttpPost]
        [Authorize(Policy = "Attendance.Take")]
        public async Task<IActionResult> TakeAttendance([FromBody] TakeEmployeeAttendanceCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize(Policy = "Attendance.View")]
        public async Task<IActionResult> GetEmployeeReport(
            long employeeId,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var result = await _mediator.Send(new GetEmployeeAttendanceReportQuery 
            { 
                EmployeeId = employeeId,
                FromDate = fromDate,
                ToDate = toDate
            });
            return Ok(result);
        }
    }
}
