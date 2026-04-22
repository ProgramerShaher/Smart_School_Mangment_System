using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Authentication;
using Smart_School_Managment_System.Core.Entities.Security;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Authentication
{
    /// <summary>
    /// معالج أمر إبطال التوكن (تسجيل خروج) - Revoke Token Command Handler
    /// </summary>
    public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RevokeTokenCommandHandler> _logger;

        public RevokeTokenCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<RevokeTokenCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("محاولة إبطال التوكن من IP: {IpAddress}", request.IpAddress);

                var refreshTokenRepo = _unitOfWork.Repository<RefreshToken>();
                var refreshToken = (await refreshTokenRepo.GetAllAsync())
                    .FirstOrDefault(rt => rt.Token == request.RefreshToken);

                if (refreshToken == null || !refreshToken.IsActive)
                {
                    _logger.LogWarning("Refresh Token غير موجود أو غير نشط");
                    return false;
                }

                // إبطال التوكن
                refreshToken.IsRevoked = true;
                refreshToken.RevokedDate = DateTime.UtcNow;
                refreshToken.RevokedByIp = request.IpAddress;

                refreshTokenRepo.Update(refreshToken);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("تم إبطال التوكن بنجاح (تسجيل خروج)");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إبطال التوكن");
                throw;
            }
        }
    }
}
