using MediatR;
using Smart_School_Managment_System.Application.DTOs.Authentication;

namespace Smart_School_Managment_System.Application.Commands.Authentication
{
    /// <summary>
    /// أمر تسجيل مستخدم جديد - Register Command
    /// </summary>
    public class RegisterCommand : IRequest<TokenResponseDto>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
    }

    /// <summary>
    /// أمر تسجيل الدخول - Login Command
    /// </summary>
    public class LoginCommand : IRequest<TokenResponseDto>
    {
        public string UsernameOrEmail { get; set; }
        public string Password { get; set; }
        public string IpAddress { get; set; } // لتسجيل IP
    }

    /// <summary>
    /// أمر تحديث التوكن - Refresh Token Command
    /// </summary>
    public class RefreshTokenCommand : IRequest<TokenResponseDto>
    {
        public string RefreshToken { get; set; }
        public string IpAddress { get; set; }
    }

    /// <summary>
    /// أمر إبطال التوكن (تسجيل خروج) - Revoke Token Command
    /// </summary>
    public class RevokeTokenCommand : IRequest<bool>
    {
        public string RefreshToken { get; set; }
        public string IpAddress { get; set; }
    }
}
