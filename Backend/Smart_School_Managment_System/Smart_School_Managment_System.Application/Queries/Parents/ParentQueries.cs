using MediatR;
using Smart_School_Managment_System.Application.DTOs.Parents;
using Smart_School_Managment_System.Core.Common;

namespace Smart_School_Managment_System.Application.Queries.Parents
{
    /// <summary>
    /// استعلام للحصول على جميع أولياء الأمور
    /// </summary>
    public class GetAllParentsQuery : IRequest<PaginatedResult<ParentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على ولي أمر بالمعرف
    /// </summary>
    public class GetParentByIdQuery : IRequest<ParentDto>
    {
        public long Id { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على ولي الأمر مع قائمة أبنائه
    /// </summary>
    public class GetParentStudentsQuery : IRequest<ParentStudentsDto>
    {
        public long ParentId { get; set; }
    }
}
