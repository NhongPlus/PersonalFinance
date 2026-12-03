using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.DTOs.Common;

namespace PersonalFinanceAPI.Extensions;

public static class QueryableExtensions
{
    // Phân trang bằng Skip/Take (offset pagination).
    // Gồm hai truy vấn SQL: COUNT(*) để biết tổng số, và SELECT ... OFFSET ... LIMIT ... để lấy một trang.
    //
    // Lưu ý: gọi sau khi đã lọc và sắp xếp, và phải có thứ tự ổn định (ví dụ thêm ThenBy(Id))
    // nếu không các trang có thể trùng hoặc thiếu bản ghi.
    public static async Task<PagedResultDto<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PagingQueryDto paging,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((paging.Page - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = paging.Page,
            PageSize = paging.PageSize
        };
    }
}
