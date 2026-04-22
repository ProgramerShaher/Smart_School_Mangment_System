using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Fees
{
    /// <summary>
    /// معالج استعلام الحصول على جميع خطط الرسوم
    /// </summary>
    public class GetAllFeePlansQueryHandler : IRequestHandler<GetAllFeePlansQuery, List<FeePlanDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllFeePlansQueryHandler> _logger;

        public GetAllFeePlansQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetAllFeePlansQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<FeePlanDto>> Handle(GetAllFeePlansQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب خطط الرسوم");

                // جلب جميع خطط الرسوم من قاعدة البيانات
                var repository = _unitOfWork.Repository<FeePlan>();
                var feePlans = await repository.GetAllAsync();

                // تحويل إلى DTOs
                var feePlanDtos = feePlans
                    .OrderBy(fp => fp.PlanName)
                    .Select(fp => new FeePlanDto
                    {
                        Id = fp.Id,
                        Name = fp.PlanName,
                        Description = fp.Description,
                        AcademicYearId = fp.AcademicYearId,
                        TotalAmount = fp.TotalAmount,
                        CreatedAt = fp.CreatedAt
                    })
                    .ToList();

                _logger.LogInformation("تم جلب {Count} خطة رسوم بنجاح", feePlanDtos.Count);

                return feePlanDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب خطط الرسوم");
                throw;
            }
        }
    }
}
