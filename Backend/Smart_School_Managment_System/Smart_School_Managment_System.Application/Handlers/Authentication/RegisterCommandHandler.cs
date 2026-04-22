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

namespace Smart_School_Managment_System.Application.Handlers.Authentication
{
    /// <summary>
    /// معالج أمر تسجيل مستخدم جديد - Register Command Handler
    /// </summary>
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, TokenResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ILogger<RegisterCommandHandler> _logger;

        public RegisterCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ILogger<RegisterCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<TokenResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء تسجيل مستخدم جديد: {Username}", request.Username);

                var userRepo = _unitOfWork.Repository<User>();

                // التحقق من عدم تكرار Username
                var normalizedUsername = request.Username.ToUpper();
                var existingUser = (await userRepo.GetAllAsync())
                    .FirstOrDefault(u => u.NormalizedUsername == normalizedUsername);

                if (existingUser != null)
                {
                    throw new Exception("اسم المستخدم موجود بالفعل");
                }

                // التحقق من عدم تكرار Email
                var normalizedEmail = request.Email.ToUpper();
                var existingEmail = (await userRepo.GetAllAsync())
                    .FirstOrDefault(u => u.NormalizedEmail == normalizedEmail);

                if (existingEmail != null)
                {
                    throw new Exception("البريد الإلكتروني موجود بالفعل");
                }

                // تشفير كلمة المرور
                _passwordHasher.CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

                // إنشاء المستخدم
                var user = new User
                {
                    Username = request.Username,
                    NormalizedUsername = normalizedUsername,
                    Email = request.Email,
                    NormalizedEmail = normalizedEmail,
                    Phone = request.Phone,
                    PasswordHash = Convert.ToBase64String(passwordHash),
                    PasswordSalt = Convert.ToBase64String(passwordSalt),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await userRepo.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // تعيين دور افتراضي (User)
                var roleRepo = _unitOfWork.Repository<Role>();
                var userRole = (await roleRepo.GetAllAsync())
                    .FirstOrDefault(r => r.NormalizedName == "USER");

                if (userRole != null)
                {
                    var userRoleRepo = _unitOfWork.Repository<UserRole>();
                    await userRoleRepo.AddAsync(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = userRole.Id,
                        AssignedDate = DateTime.UtcNow
                    });
                    await _unitOfWork.SaveChangesAsync();
                }

                // توليد Tokens
                var accessToken = _tokenService.GenerateAccessToken(user, new List<string> { "User" }, new List<string>());
                var refreshTokenString = _tokenService.GenerateRefreshToken();

                var refreshToken = new RefreshToken
                {
                    Token = refreshTokenString,
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    CreatedByIp = "0.0.0.0",
                    CreatedAt = DateTime.UtcNow
                };

                var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
                await refreshTokenRepo.AddAsync(refreshToken);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("تم تسجيل المستخدم بنجاح: {Username}", user.Username);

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
                        Roles = new[] { "User" }
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تسجيل المستخدم: {Username}", request.Username);
                throw;
            }
        }
    }
}
