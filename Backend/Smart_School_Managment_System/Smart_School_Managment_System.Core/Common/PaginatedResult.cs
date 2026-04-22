using System.Collections.Generic;

namespace Smart_School_Managment_System.Core.Common
{
    /// <summary>
    /// نتيجة مقسمة إلى صفحات - Paginated Result
    /// </summary>
    public class PaginatedResult<T>
    {
        public PaginatedResult() { }

        public PaginatedResult(List<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }

        public List<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)System.Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
