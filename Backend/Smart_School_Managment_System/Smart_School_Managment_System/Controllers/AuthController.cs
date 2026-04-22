using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_School_Managment_System.Application.Commands.Authentication;
using Smart_School_Managment_System.Application.DTOs.Authentication;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Controllers
{
    /// <summary>
    /// وحدة تحكم المصادقة - Authentication Controller
    /// يوفر endpoints للتسجيل وتسجيل الدخول والخروج
    /// جميع Endpoints متاحة بدون مصادقة [AllowAnonymous]
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : BaseApiController
    {
        public AuthController(IMediator mediator) : base(mediator)
        {
        }

        /// <summary>
        /// تسجيل مستخدم جديد
        /// </summary>
        /// <param name="dto">بيانات التسجيل</param>
        /// <returns>Access Token + Refresh Token</returns>
        /// <response code="200">تم التسجيل بنجاح</response>
        /// <response code="400">بيانات غير صحيحة أو اسم المستخدم موجود</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(TokenResponseDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var command = new RegisterCommand
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                Phone = dto.Phone
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// تسجيل الدخول
        /// </summary>
        /// <param name="dto">بيانات تسجيل الدخول</param>
        /// <returns>Access Token + Refresh Token</returns>
        /// <response code="200">تم تسجيل الدخول بنجاح</response>
        /// <response code="400">اسم المستخدم أو كلمة المرور غير صحيحة</response>
        /// <response code="423">الحساب مقفل</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(423)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

            var command = new LoginCommand
            {
                UsernameOrEmail = dto.UsernameOrEmail,
                Password = dto.Password,
                IpAddress = ipAddress
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// تحديث التوكن (Refresh Token)
        /// </summary>
        /// <param name="dto">Refresh Token الحالي</param>
        /// <returns>Access Token + Refresh Token جديدين</returns>
        /// <response code="200">تم التحديث بنجاح</response>
        /// <response code="400">Refresh Token غير صالح</response>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(TokenResponseDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

            var command = new RefreshTokenCommand
            {
                RefreshToken = dto.RefreshToken,
                IpAddress = ipAddress
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        /// <summary>
        /// تسجيل الخروج (إبطال Refresh Token)
        /// </summary>
        /// <param name="dto">Refresh Token المراد إبطاله</param>
        /// <returns>نجاح العملية</returns>
        /// <response code="200">تم تسجيل الخروج بنجاح</response>
        [HttpPost("revoke")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenDto dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

            var command = new RevokeTokenCommand
            {
                RefreshToken = dto.RefreshToken,
                IpAddress = ipAddress
            };

            var result = await _mediator.Send(command);
            
            if (result)
            {
                return Ok(new { message = "تم تسجيل الخروج بنجاح" });
            }

            return BadRequest(new { message = "فشل تسجيل الخروج" });
        }
    }
}
