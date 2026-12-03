namespace PersonalFinanceAPI.DTOs.Budget;

public class BudgetResponseDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal LimitAmount { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    // Tổng chi tiêu của danh mục trong tháng
    public decimal Spent { get; set; }
    public decimal Remaining { get; set; }
    public decimal PercentUsed { get; set; }
    public bool IsOverLimit { get; set; }
}
