using MediatR;
using Smart_School_Managment_System.Application.DTOs.Fees;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Fees
{
    /// <summary>
    /// Query لجلب جميع خطط الرسوم
    /// </summary>
    public class GetAllFeePlansQuery : IRequest<List<FeePlanDto>>
    {
    }
}
