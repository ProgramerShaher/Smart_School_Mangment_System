using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Transportation;
using Smart_School_Managment_System.Application.Queries.Transportation;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// متحكم إدارة اشتراكات النقل
    /// </summary>
    [ApiController]
    [Route("api/transport-subscriptions")]
    public class TransportSubscriptionsController : BaseApiController
    {
        public TransportSubscriptionsController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// تسجيل طالب في خدمة النقل (إنشاء اشتراك)
        /// </summary>
        /// <param name="command">بيانات الاشتراك</param>
        /// <returns>تفاصيل الاشتراك الذي تم إنشاؤه</returns>
        [HttpPost]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> AssignStudent([FromBody] AssignStudentToTransportCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// جلب تفاصيل اشتراك النقل لطالب محدد
        /// </summary>
        /// <param name="studentId">معرف الطالب</param>
        /// <returns>بيانات الاشتراك</returns>
        [HttpGet("student/{studentId}")]
        [Authorize(Policy = "Transportation.View")]
        public async Task<IActionResult> GetStudentSubscription(long studentId)
        {
            var result = await _mediator.Send(new GetStudentTransportQuery { StudentId = studentId });
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// إلغاء اشتراك طالب في النقل
        /// </summary>
        /// <param name="command">أمر الإلغاء</param>
        /// <returns>نتيجة العملية</returns>
        [HttpPost("remove")]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> RemoveStudent([FromBody] RemoveStudentFromTransportCommand command)
        {
            var result = await _mediator.Send(command);
            return result ? Ok() : NotFound();
        }
    }
}
