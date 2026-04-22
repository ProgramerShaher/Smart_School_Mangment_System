using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Authentication;
using Smart_School_Managment_System.Application.DTOs.Authentication;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Core.Entities.Security;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Handlers.Authentication
{
    /// <summary>
    /// معالج أمر تسجيل الدخول - Login Command Handler
    /// 
    /// آلية العمل:
    /// 1. البحث عن المستخدم (Username أو Email)
    /// 2. التحقق من حالة الحساب (IsLocked)
    /// 3. التحقق من كلمة المرور
    /// 4. إدارة محاولات الدخول الفاشلة (Account Locking)
    /// 5. جلب Roles و Permissions
    /// 6. توليد Access Token + Refresh Token
    /// 7. حفظ Refresh Token في قاعدة البيانات
    /// 8. تحديث LastLogin
    /// 9. تسجيل العملية (Audit)
    /// </summary>
    public class LoginCommandHandler : IRequestHandler<LoginCommand, TokenResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ILogger<LoginCommandHandler> _logger;
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 30;

        public LoginCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ILogger<LoginCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<TokenResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("محاولة تسجيل دخول: {UsernameOrEmail} من IP: {IpAddress}",
                    request.UsernameOrEmail, request.IpAddress);

                // 1. البحث عن المستخدم
                var userRepo = _unitOfWork.Repository<User>();
                var normalizedInput = request.UsernameOrEmail.ToUpper();
                
                var user = (await userRepo.GetAllAsync())
                    .FirstOrDefault(u => u.NormalizedUsername == normalizedInput || 
                                        u.NormalizedEmail == normalizedInput);

                if (user == null)
                {
                    _logger.LogWarning("فشل تسجيل الدخول: المستخدم غير موجود - {UsernameOrEmail}", 
                        request.UsernameOrEmail);
                    throw new Exception("اسم المستخدم أو كلمة المرور غير صحيحة");
                }

                // 2. التحقق من قفل الحساب
                if (user.IsLocked && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    _logger.LogWarning("محاولة دخول لحساب مقفل: {Username}", user.Username);
                    throw new Exception($"الحساب مقفل حتى {user.LockoutEnd.Value.ToLocalTime():yyyy-MM-dd HH:mm}");
                }

                // إلغاء القفل إذا انتهت مدته
                if (user.IsLocked && user.LockoutEnd.HasValue && user.LockoutEnd.Value <= DateTime.UtcNow)
                {
                    user.IsLocked = false;
                    user.LockoutEnd = null;
                    user.FailedLoginAttempts = 0;
                }

                // 3. التحقق من كلمة المرور
                var passwordHash = Convert.FromBase64String(user.PasswordHash);
                var passwordSalt = Convert.FromBase64String(user.PasswordSalt);
                
                if (!_passwordHasher.VerifyPasswordHash(request.Password, passwordHash, passwordSalt))
                {
                    // زيادة محاولات الفشل
                    user.FailedLoginAttempts++;

                    // قفل الحساب بعد 5 محاولات فاشلة
                    if (user.FailedLoginAttempts >= MaxFailedAttempts)
                    {
                        user.IsLocked = true;
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                        _logger.LogWarning("تم قفل الحساب بعد {Attempts} محاولات فاشلة: {Username}", 
                            MaxFailedAttempts, user.Username);
                    }

                    userRepo.Update(user);
                    await _unitOfWork.SaveChangesAsync();

                    _logger.LogWarning("فشل تسجيل الدخول: كلمة مرور خاطئة - {Username} (محاولة {Attempt}/{Max})",
                        user.Username, user.FailedLoginAttempts, MaxFailedAttempts);
                    
                    throw new Exception("اسم المستخدم أو كلمة المرور غير صحيحة");
                }

                // 4. جلب Roles و Permissions
                var userRoleRepo = _unitOfWork.Repository<UserRole>();
                var roleRepo = _unitOfWork.Repository<Role>();
                var rolePermissionRepo = _unitOfWork.Repository<RolePermission>();
                var permissionRepo = _unitOfWork.Repository<Permission>();

                var userRoles = (await userRoleRepo.GetAllAsync())
                    .Where(ur => ur.UserId == user.Id)
                    .ToList();

                var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
                var roles = (await roleRepo.GetAllAsync())
                    .Where(r => roleIds.Contains(r.Id))
                    .Select(r => r.Name)
                    .ToList();

                var rolePermissions = (await rolePermissionRepo.GetAllAsync())
                    .Where(rp => roleIds.Contains(rp.RoleId))
                    .ToList();

                var permissionIds = rolePermissions.Select(rp => rp.PermissionId).ToList();
                var permissions = (await permissionRepo.GetAllAsync())
                    .Where(p => permissionIds.Contains(p.Id))
                    .Select(p => p.Name)
                    .ToList();

                // 5. توليد Tokens
                var accessToken = _tokenService.GenerateAccessToken(user, roles, permissions);
                var refreshTokenString = _tokenService.GenerateRefreshToken();

                // 6. حفظ Refresh Token
                var refreshToken = new RefreshToken
                {
                    Token = refreshTokenString,
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    CreatedByIp = request.IpAddress,
                    CreatedAt = DateTime.UtcNow
                };

                var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
                await refreshTokenRepo.AddAsync(refreshToken);

                // 7. تحديث بيانات المستخدم
                user.LastLogin = DateTime.UtcNow;
                user.FailedLoginAttempts = 0; // إعادة تعيين المحاولات الفاشلة
                userRepo.Update(user);

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("تسجيل دخول ناجح: {Username} من IP: {IpAddress}", 
                    user.Username, request.IpAddress);

                // 8. إرجاع النتيجة
                return new TokenResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenString,
                    AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15),
                    RefreshTokenExpiry = refreshToken.ExpiryDate,
                    User = new UserInfoDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        Roles = roles.ToArray()
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تسجيل الدخول: {UsernameOrEmail}", request.UsernameOrEmail);
                throw;
            }
        }
    }
}
