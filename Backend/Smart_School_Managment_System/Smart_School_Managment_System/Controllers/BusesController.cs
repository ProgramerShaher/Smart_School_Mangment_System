using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Transportation;
using Smart_School_Managment_System.Application.Queries.Transportation;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// متحكم إدارة الحافلات المدرسية
    /// </summary>
    [ApiController]
    [Route("api/buses")]
    public class BusesController : BaseApiController
    {
        public BusesController(IMediator mediator) : base(mediator) { }

        /// <summary>
        /// جلب جميع الحافلات مع إمكانية الفلترة حسب الحالة
        /// </summary>
        /// <param name="status">حالة الحافلة (اختياري)</param>
        /// <returns>قائمة الحافلات</returns>
        [HttpGet]
        [Authorize(Policy = "Transportation.View")]
        public async Task<IActionResult> GetAll([FromQuery] string status = null)
        {
            var result = await _mediator.Send(new GetAllBusesQuery { Status = status });
            return Ok(result);
        }

        /// <summary>
        /// جلب تفاصيل حافلة محددة
        /// </summary>
        /// <param name="id">معرف الحافلة</param>
        /// <returns>بيانات الحافلة</returns>
        [HttpGet("{id}")]
        [Authorize(Policy = "Transportation.View")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _mediator.Send(new GetBusByIdQuery { Id = id });
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// إضافة حافلة جديدة
        /// </summary>
        /// <param name="command">بيانات الحافلة الجديدة</param>
        /// <returns>الحافلة التي تم إنشاؤها</returns>
        [HttpPost]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> Create([FromBody] CreateBusCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>
        /// تحديث بيانات حافلة موجودة
        /// </summary>
        /// <param name="id">معرف الحافلة</param>
        /// <param name="command">البيانات الجديدة</param>
        /// <returns>بيانات الحافلة المحدثة</returns>
        [HttpPut("{id}")]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateBusCommand command)
        {
            if (id != command.Id) return BadRequest();
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// حذف حافلة من النظام
        /// </summary>
        /// <param name="id">معرف الحافلة</param>
        /// <returns>نتيجة الحذف</returns>
        [HttpDelete("{id}")]
        [Authorize(Policy = "Transportation.Manage")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _mediator.Send(new DeleteBusCommand { Id = id });
            return result ? Ok() : NotFound();
        }

        /// <summary>
        /// جلب قائمة الطلاب المشتركين في حافلة معينة
        /// </summary>
        /// <param name="id">معرف الحافلة</param>
        /// <returns>قائمة اشتراكات الطلاب</returns>
        [HttpGet("{id}/passengers")]
        [Authorize(Policy = "Transportation.View")]
        public async Task<IActionResult> GetPassengers(long id)
        {
            var result = await _mediator.Send(new GetBusPassengersQuery { BusId = id });
            return Ok(result);
        }
    }
}
