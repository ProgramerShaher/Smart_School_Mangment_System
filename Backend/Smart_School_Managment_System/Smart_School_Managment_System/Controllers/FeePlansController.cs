using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using Smart_School_Managment_System.Controllers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.API.Controllers
{
    /// <summary>
    /// Controller لإدارة خطط الرسوم
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]
    public class FeePlansController : BaseApiController
    {
        public FeePlansController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// جلب جميع خطط الرسوم
        /// </summary>
        /// <returns>قائمة بجميع خطط الرسوم</returns>
        [HttpGet]
        public async Task<ActionResult<List<FeePlanDto>>> GetAll()
        {
            var feePlans = await _mediator.Send(new GetAllFeePlansQuery());
            return Ok(feePlans);
        }
    }
}
