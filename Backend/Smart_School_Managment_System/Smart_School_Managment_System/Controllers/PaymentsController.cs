using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الدفعات - Payments Controller
    /// يوفر endpoints لإدارة الدفعات مع توليد إيصالات تلقائية
    /// </summary>
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : BaseApiController
    {
        public PaymentsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على سجل الدفعات مع Pagination
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Payment.View")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetPaymentHistory(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] long? studentId = null,
            [FromQuery] System.DateTime? fromDate = null,
            [FromQuery] System.DateTime? toDate = null,
            [FromQuery] string paymentMethod = null)
        {
            var query = new GetPaymentHistoryQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                StudentId = studentId,
                FromDate = fromDate,
                ToDate = toDate,
                PaymentMethod = paymentMethod
            };
            var payments = await _mediator.Send(query);
            return Ok(payments);
        }

        /// <summary>
        /// الحصول على دفعة بالمعرف
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Policy = "Payment.View")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetPaymentById(long id)
        {
            var query = new GetPaymentByIdQuery { Id = id };
            var payment = await _mediator.Send(query);
            
            if (payment == null)
                return NotFound(new { message = $"لم يتم العثور على الدفعة بالمعرف {id}" });
            
            return Ok(payment);
        }

        /// <summary>
        /// تسجيل دفعة جديدة ⭐ مع توليد رقم إيصال تلقائي
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "Payment.Record")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RecordPayment([FromBody] RecordPaymentCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var payment = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPaymentById), new { id = payment.Id }, payment);
        }

        /// <summary>
        /// الحصول على إحصائيات تحصيل الرسوم
        /// </summary>
        [HttpGet("stats")]
        [Authorize(Policy = "Reports.Financial")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetCollectionStats([FromQuery] long academicYearId)
        {
            var query = new GetFeeCollectionStatsQuery { AcademicYearId = academicYearId };
            var stats = await _mediator.Send(query);
            return Ok(stats);
        }
    }
}
