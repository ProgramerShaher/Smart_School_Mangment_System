using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Communication;
using Smart_School_Managment_System.Application.Queries.Communication;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// متحكم إدارة الإشعارات
    /// </summary>
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : BaseApiController
    {
        public NotificationsController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// جلب إشعارات المستخدم الحالي
        /// </summary>
        /// <param name="unreadOnly">عرض غير المقروءة فقط</param>
        /// <returns>قائمة الإشعارات</returns>
        [HttpGet]
        [Authorize(Policy = "Communication.View")]
        public async Task<IActionResult> GetMyNotifications([FromQuery] bool unreadOnly = false)
        {
            var result = await _mediator.Send(new GetUserNotificationsQuery { UnreadOnly = unreadOnly });
            return Ok(result);
        }

        /// <summary>
        /// جلب عدد الإشعارات غير المقروءة
        /// </summary>
        /// <returns>عدد الإشعارات</returns>
        [HttpGet("unread-count")]
        [Authorize(Policy = "Communication.View")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _mediator.Send(new GetUnreadNotificationsCountQuery());
            return Ok(result);
        }

        /// <summary>
        /// إرسال إشعار جديد (للمشرفين فقط)
        /// </summary>
        /// <param name="command">بيانات الإشعار</param>
        /// <returns>الإشعار المرسل</returns>
        [HttpPost]
        [Authorize(Policy = "Communication.Broadcast")]
        public async Task<IActionResult> Send([FromBody] SendNotificationCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result); // Should be CreatedAtAction
        }

        /// <summary>
        /// تحديد إشعار كمقروء
        /// </summary>
        /// <param name="id">معرف الإشعار</param>
        /// <returns>نتيجة العملية</returns>
        [HttpPut("{id}/read")]
        [Authorize(Policy = "Communication.View")]
        public async Task<IActionResult> MarkAsRead(long id)
        {
            var result = await _mediator.Send(new MarkNotificationAsReadCommand { NotificationId = id });
            return result ? Ok() : NotFound();
        }
    }
}
