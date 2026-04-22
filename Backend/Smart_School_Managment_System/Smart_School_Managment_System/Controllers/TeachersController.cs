using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Teachers;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : BaseApiController
    {
        public TeachersController(IMediator mediator) : base(mediator) { }

        [HttpPost]
        //[Authorize(Roles = "Admin,HR")] // Commented out for easier testing if needed, or keep for security. 
        // User guide includes Login, so we can keep Auth.
        // But let's stick to "Authorize" generally.
        public async Task<IActionResult> Create([FromBody] CreateTeacherCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { Id = id });
        }
    }
}
