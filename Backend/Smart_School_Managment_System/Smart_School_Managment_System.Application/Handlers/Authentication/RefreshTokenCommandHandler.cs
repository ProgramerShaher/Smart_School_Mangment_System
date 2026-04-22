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
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Handlers.Authentication
{
    /// <summary>
    /// معالج أمر تحديث التوكن - Refresh Token Command Handler
    /// يطبق Token Rotation لأمان إضافي
    /// </summary>
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, TokenResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly ILogger<RefreshTokenCommandHandler> _logger;

        public RefreshTokenCommandHandler(
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            ILogger<RefreshTokenCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<TokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("محاولة تحديث التوكن من IP: {IpAddress}", request.IpAddress);

                var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
                var refreshToken = (await refreshTokenRepo.GetAllAsync())
                    .FirstOrDefault(rt => rt.Token == request.RefreshToken);

                if (refreshToken == null)
                {
                    _logger.LogWarning("Refresh Token غير موجود");
                    throw new Exception("Refresh Token غير صالح");
                }

                if (!refreshToken.IsActive)
                {
                    _logger.LogWarning("Refresh Token غير نشط (منتهي أو مُبطل)");
                    throw new Exception("Refresh Token غير صالح");
                }

                // جلب المستخدم
                var userRepo = _unitOfWork.Repository<User>();
                var user = await userRepo.GetByIdAsync(refreshToken.UserId);

                if (user == null || !user.IsActive)
                {
                    throw new Exception("المستخدم غير موجود أو غير نشط");
                }

                // جلب Roles و Permissions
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

                // توليد Tokens جديدة
                var newAccessToken = _tokenService.GenerateAccessToken(user, roles, permissions);
                var newRefreshTokenString = _tokenService.GenerateRefreshToken();

                // Token Rotation: إبطال التوكن القديم
                refreshToken.IsRevoked = true;
                refreshToken.RevokedDate = DateTime.UtcNow;
                refreshToken.RevokedByIp = request.IpAddress;
                refreshToken.ReplacedByToken = newRefreshTokenString;
                refreshTokenRepo.Update(refreshToken);

                // إنشاء Refresh Token جديد
                var newRefreshToken = new RefreshToken
                {
                    Token = newRefreshTokenString,
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    CreatedByIp = request.IpAddress,
                    CreatedAt = DateTime.UtcNow
                };

                await refreshTokenRepo.AddAsync(newRefreshToken);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("تم تحديث التوكن بنجاح للمستخدم: {Username}", user.Username);

                return new TokenResponseDto
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshTokenString,
                    AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15),
                    RefreshTokenExpiry = newRefreshToken.ExpiryDate,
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
                _logger.LogError(ex, "خطأ أثناء تحديث التوكن");
                throw;
            }
        }
    }
}
