using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Transportation;
using Smart_School_Managment_System.Application.Queries.Transportation;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// متحكم إدارة مسارات النقل
    /// </summary>
    [ApiController]
    [Route("api/routes")]
    public class RoutesController : BaseApiController
    {
        public RoutesController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// جلب جميع المسارات المتاحة
        /// </summary>
        /// <returns>قائمة المسارات</returns>
        [HttpGet]
        [Authorize(Policy = "Transportation.View")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllRoutesQuery());
            return Ok(result);
        }

        /// <summary>
        /// إضافة مسار جديد
        /// </summary>
        /// <param name="command">بيانات المسار</param>
        /// <returns>المسار الجديد</returns>
        [HttpPost]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> Create([FromBody] CreateRouteCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result); // Should ideally be CreatedAtAction
        }

        /// <summary>
        /// حذف مسار
        /// </summary>
        /// <param name="id">معرف المسار</param>
        /// <returns>نتيجة الحذف</returns>
        [HttpDelete("{id}")]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _mediator.Send(new DeleteRouteCommand { Id = id });
            return result ? Ok() : NotFound();
        }
    }
}
