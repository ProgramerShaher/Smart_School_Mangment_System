using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Communication;
using Smart_School_Managment_System.Application.Queries.Communication;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// متحكم المراسلات المباشرة
    /// </summary>
    [ApiController]
    [Route("api/messages")]
    public class MessagesController : BaseApiController
    {
        public MessagesController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// جلب صندوق الوارد
        /// </summary>
        /// <returns>الرسائل الواردة</returns>
        [HttpGet("inbox")]
        [Authorize(Policy = "Communication.Message")]
        public async Task<IActionResult> GetInbox()
        {
            var result = await _mediator.Send(new GetUserInboxQuery());
            return Ok(result);
        }

        /// <summary>
        /// جلب صندوق الصادر
        /// </summary>
        /// <returns>الرسائل المرسلة</returns>
        [HttpGet("sent")]
        [Authorize(Policy = "Communication.Message")]
        public async Task<IActionResult> GetSent()
        {
            var result = await _mediator.Send(new GetUserSentMessagesQuery());
            return Ok(result);
        }

        /// <summary>
        /// قراءة تفاصيل رسالة
        /// </summary>
        /// <param name="id">معرف الرسالة</param>
        /// <returns>تفاصيل الرسالة</returns>
        [HttpGet("{id}")]
        [Authorize(Policy = "Communication.Message")]
        public async Task<IActionResult> GetDetails(long id)
        {
            var result = await _mediator.Send(new GetMessageDetailsQuery { MessageId = id });
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// إرسال رسالة جديدة
        /// </summary>
        /// <param name="command">محتوى الرسالة</param>
        /// <returns>الرسالة المرسلة</returns>
        [HttpPost]
        [Authorize(Policy = "Communication.Message")]
        public async Task<IActionResult> Send([FromBody] SendMessageCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// تحديد رسالة كمقروءة
        /// </summary>
        /// <param name="id">معرف الرسالة</param>
        /// <returns>نتيجة العملية</returns>
        [HttpPut("{id}/read")]
        [Authorize(Policy = "Communication.Message")]
        public async Task<IActionResult> MarkAsRead(long id)
        {
            var result = await _mediator.Send(new MarkMessageAsReadCommand { MessageId = id });
            return result ? Ok() : NotFound();
        }
    }
}
