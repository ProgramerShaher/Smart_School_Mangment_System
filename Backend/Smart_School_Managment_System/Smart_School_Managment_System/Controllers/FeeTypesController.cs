using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم أنواع الرسوم - Fee Types Controller
    /// يوفر endpoints لإدارة أنواع الرسوم
    /// </summary>
    [ApiController]
    [Route("api/fee-types")]
    public class FeeTypesController : BaseApiController
    {
        public FeeTypesController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع أنواع الرسوم
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "Fee.View")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllFeeTypes(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? isActive = null)
        {
            var query = new GetAllFeeTypesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive
            };
            var feeTypes = await _mediator.Send(query);
            return Ok(feeTypes);
        }

        /// <summary>
        /// إنشاء نوع رسوم جديد
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "Fee.Manage")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateFeeType([FromBody] CreateFeeTypeCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var feeType = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAllFeeTypes), new { id = feeType.Id }, feeType);
        }
    }
}
