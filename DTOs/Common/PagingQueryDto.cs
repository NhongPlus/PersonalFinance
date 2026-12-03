using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.Common;

// Tham số phân trang và sắp xếp, nhận từ query string.
// Ví dụ: GET /api/transactions?page=2&pageSize=20&sortBy=amount&sortDesc=false
public class PagingQueryDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Page phải từ 1 trở lên.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize phải từ 1 đến 100.")]
    public int PageSize { get; set; } = 20;

    // Tên cột để sắp xếp. Giá trị hợp lệ do service quy định, tránh nhận tên cột tùy ý.
    public string? SortBy { get; set; }

    public bool SortDesc { get; set; } = true;
}
