using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// Payrolls Controller - كشوف الرواتب ⭐
    /// </summary>
    [ApiController]
    [Route("api/payrolls")]
    public class PayrollsController : BaseApiController
    {
        public PayrollsController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// توليد كشف راتب تلقائي ⭐
        /// </summary>
        [HttpPost("generate")]
        [Authorize(Policy = "Payroll.Generate")]
        public async Task<IActionResult> GeneratePayroll([FromBody] GeneratePayrollCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Payroll.View")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _mediator.Send(new GetPayrollByIdQuery { Id = id });
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// تقرير كشوف الرواتب الشهري
        /// </summary>
        [HttpGet("monthly")]
        [Authorize(Policy = "Payroll.View")]
        public async Task<IActionResult> GetMonthlyReport([FromQuery] int month, [FromQuery] int year)
        {
            var result = await _mediator.Send(new GetMonthlyPayrollReportQuery { Month = month, Year = year });
            return Ok(result);
        }
    }
}
