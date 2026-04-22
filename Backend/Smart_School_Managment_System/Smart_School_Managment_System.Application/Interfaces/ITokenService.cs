using Smart_School_Managment_System.Core.Entities.Security;
using System.Collections.Generic;
using System.Security.Claims;

namespace Smart_School_Managment_System.Application.Interfaces
{
    /// <summary>
    /// واجهة خدمة التوكنز - Token Service Interface
    /// تدير JWT Access Tokens و Refresh Tokens
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// توليد Access Token (JWT)
        /// 
        /// يحتوي على:
        /// - UserId
        /// - Username
        /// - Email
        /// - Roles
        /// - Permissions (Claims)
        /// 
        /// مدة الصلاحية: 15 دقيقة (قصيرة للأمان)
        /// </summary>
        /// <param name="user">المستخدم</param>
        /// <param name="roles">أدوار المستخدم</param>
        /// <param name="permissions">صلاحيات المستخدم</param>
        /// <returns>JWT Token (string)</returns>
        string GenerateAccessToken(User user, List<string> roles, List<string> permissions);

        /// <summary>
        /// توليد Refresh Token (GUID عشوائي)
        /// 
        /// مدة الصلاحية: 7 أيام (طويلة للراحة)
        /// يُخزن في قاعدة البيانات للتحكم والأمان
        /// </summary>
        /// <returns>Refresh Token (GUID string)</returns>
        string GenerateRefreshToken();

        /// <summary>
        /// استخراج Claims من Access Token منتهي الصلاحية
        /// 
        /// يُستخدم عند Refresh Token لاستخراج معلومات المستخدم
        /// دون الحاجة للتحقق من صلاحية التوكن
        /// </summary>
        /// <param name="token">Access Token منتهي الصلاحية</param>
        /// <returns>ClaimsPrincipal يحتوي على Claims المستخدم</returns>
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
