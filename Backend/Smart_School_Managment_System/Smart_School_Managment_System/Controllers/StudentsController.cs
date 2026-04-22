using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Application.Queries.Students;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم الطلاب - Students Controller
    /// يوفر endpoints لإدارة الطلاب (CRUD)
    /// Thin Controller: لا يحتوي على منطق عمل، يمرر الطلبات إلى MediatR فقط
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : BaseApiController
    {
        public StudentsController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// الحصول على جميع الطلاب مع دعم Pagination
        /// </summary>
        /// <param name="pageNumber">رقم الصفحة (الافتراضي: 1)</param>
        /// <param name="pageSize">عدد السجلات في الصفحة (الافتراضي: 10)</param>
        /// <returns>قائمة الطلاب</returns>
        /// <response code="200">تم جلب القائمة بنجاح</response>
        [HttpGet]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetAllStudents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllStudentsQuery { PageNumber = pageNumber, PageSize = pageSize };
            var students = await _mediator.Send(query);
            return Ok(students);
        }

        /// <summary>
        /// الحصول على طالب واحد بالمعرف
        /// </summary>
        /// <param name="id">المعرف الفريد للطالب</param>
        /// <returns>بيانات الطالب</returns>
        /// <response code="200">تم العثور على الطالب</response>
        /// <response code="404">لم يتم العثور على الطالب</response>
        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetStudentById(long id)
        {
            var query = new GetStudentByIdQuery { Id = id };
            var student = await _mediator.Send(query);

            if (student == null)
            {
                return NotFound(new { message = $"لم يتم العثور على الطالب بالمعرف {id}" });
            }

            return Ok(student);
        }

        /// <summary>
        /// إنشاء طالب جديد
        /// </summary>
        /// <param name="command">بيانات الطالب الجديد</param>
        /// <returns>بيانات الطالب المُنشأ</returns>
        /// <response code="201">تم إنشاء الطالب بنجاح</response>
        /// <response code="400">بيانات غير صحيحة</response>
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        /// <summary>
        /// تحديث بيانات طالب موجود
        /// </summary>
        /// <param name="id">المعرف الفريد للطالب</param>
        /// <param name="command">البيانات المحدثة</param>
        /// <returns>بيانات الطالب المحدثة</returns>
        /// <response code="200">تم التحديث بنجاح</response>
        /// <response code="400">بيانات غير صحيحة أو تعارض في المعرف</response>
        /// <response code="404">لم يتم العثور على الطالب</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateStudent(long id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(new { message = "تعارض في المعرف بين URL والبيانات المرسلة" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = await _mediator.Send(command);
            return Ok(student);
        }

        /// <summary>
        /// تسجيل طالب في شعبة دراسية
        /// </summary>
        /// <param name="command">بيانات التسجيل (الطالب، الشعبة، السنة)</param>
        /// <returns>معرف سجل التسجيل</returns>
        /// <response code="200">تم التسجيل بنجاح</response>
        /// <response code="400">خطأ في البيانات أو السعة مكتملة</response>
        [HttpPost("enroll")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        // [Authorize(Policy = "Student.Create")] // يمكن تفعيل السياسة هنا
        public async Task<IActionResult> EnrollStudent([FromBody] EnrollStudentInClassCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                return Ok(new { enrollmentId = result, message = "تم تسجيل الطالب بنجاح" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// جلب طلاب صف معين (عبر جميع شعبه)
        /// </summary>
        /// <param name="classId">معرف الصف</param>
        /// <returns>قائمة الطلاب</returns>
        [HttpGet("class/{classId}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> GetStudentsByClass(long classId)
        {
            var query = new GetStudentsByClassQuery { ClassId = classId };
            var students = await _mediator.Send(query);
            return Ok(students);
        }

        /// <summary>
        /// حذف طالب (Soft Delete - حذف منطقي)
        /// </summary>
        /// <param name="id">المعرف الفريد للطالب</param>
        /// <returns>لا يوجد محتوى</returns>
        /// <response code="204">تم الحذف بنجاح</response>
        /// <response code="404">لم يتم العثور على الطالب</response>
        /// <remarks>
        /// ملاحظة: هذا حذف منطقي (Soft Delete)
        /// السجل لا يُحذف فعلياً من قاعدة البيانات
        /// يتم تعيين IsDeleted = true فقط
        /// </remarks>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteStudent(long id)
        {
            var command = new DeleteStudentCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
            {
                return NotFound(new { message = $"لم يتم العثور على الطالب بالمعرف {id}" });
            }

            return NoContent();
        }
    }
}
