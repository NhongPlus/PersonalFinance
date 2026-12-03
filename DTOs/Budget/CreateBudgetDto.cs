using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.Budget;

public class CreateBudgetDto
{
    [Required]
    public int CategoryId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999", ErrorMessage = "Hạn mức phải lớn hơn 0.")]
    public decimal LimitAmount { get; set; }

    [Range(1, 12, ErrorMessage = "Tháng phải từ 1 đến 12.")]
    public int Month { get; set; }

    [Range(2000, 2100, ErrorMessage = "Năm không hợp lệ.")]
    public int Year { get; set; }
}
