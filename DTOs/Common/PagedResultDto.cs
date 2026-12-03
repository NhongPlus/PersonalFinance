namespace PersonalFinanceAPI.DTOs.Common;

// Kết quả trả về của một trang dữ liệu
public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();

    // Tổng số bản ghi thỏa điều kiện, không phải số bản ghi trong trang này
    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalPages => PageSize == 0
        ? 0
        : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
