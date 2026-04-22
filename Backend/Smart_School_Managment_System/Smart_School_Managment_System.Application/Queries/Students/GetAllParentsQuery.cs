using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Students
{
    /// <summary>
    /// استعلام للحصول على قائمة أولياء الأمور
    /// </summary>
    public class GetAllParentsQuery : IRequest<List<ParentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
