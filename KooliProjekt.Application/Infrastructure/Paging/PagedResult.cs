using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        public static PagedResult<T> Empty(int pageSize) => new()
        {
            CurrentPage = 0,
            PageSize = pageSize,
            PageCount = 0,
            RowCount = 0
        };
    }
}
