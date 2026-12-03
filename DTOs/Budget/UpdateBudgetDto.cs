using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.Budget;

// Chỉ cho sửa hạn mức. Danh mục và tháng/năm là khóa của ngân sách, muốn đổi thì xóa và tạo lại.
public class UpdateBudgetDto
{
    [Range(typeof(decimal), "0.01", "999999999999", ErrorMessage = "Hạn mức phải lớn hơn 0.")]
    public decimal LimitAmount { get; set; }
}
