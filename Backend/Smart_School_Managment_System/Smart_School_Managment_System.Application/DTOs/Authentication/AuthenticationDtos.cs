using System;

namespace Smart_School_Managment_System.Application.DTOs.Authentication
{
    /// <summary>
    /// DTO لتسجيل مستخدم جديد - Register DTO
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// اسم المستخدم (مطلوب - فريد)
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// البريد الإلكتروني (مطلوب - فريد)
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// كلمة المرور (مطلوب)
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// رقم الهاتف (اختياري)
        /// </summary>
        public string Phone { get; set; }
    }

    /// <summary>
    /// DTO لتسجيل الدخول - Login DTO
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// اسم المستخدم أو البريد الإلكتروني
        /// </summary>
        public string UsernameOrEmail { get; set; }

        /// <summary>
        /// كلمة المرور
        /// </summary>
        public string Password { get; set; }
    }

    /// <summary>
    /// DTO لاستجابة التوكنز - Token Response DTO
    /// </summary>
    public class TokenResponseDto
    {
        /// <summary>
        /// Access Token (JWT) - مدة صلاحية قصيرة (15 دقيقة)
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Refresh Token - مدة صلاحية طويلة (7 أيام)
        /// </summary>
        public string RefreshToken { get; set; }

        /// <summary>
        /// تاريخ انتهاء صلاحية Access Token
        /// </summary>
        public DateTime AccessTokenExpiry { get; set; }

        /// <summary>
        /// تاريخ انتهاء صلاحية Refresh Token
        /// </summary>
        public DateTime RefreshTokenExpiry { get; set; }

        /// <summary>
        /// معلومات المستخدم
        /// </summary>
        public UserInfoDto User { get; set; }
    }

    /// <summary>
    /// DTO لمعلومات المستخدم الأساسية
    /// </summary>
    public class UserInfoDto
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string[] Roles { get; set; }
    }

    /// <summary>
    /// DTO لتحديث التوكن - Refresh Token DTO
    /// </summary>
    public class RefreshTokenDto
    {
        /// <summary>
        /// Refresh Token الحالي
        /// </summary>
        public string RefreshToken { get; set; }
    }
}
