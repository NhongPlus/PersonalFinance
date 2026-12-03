namespace PersonalFinanceAPI.DTOs.Dashboard;

public class CategorySummaryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class DashboardResponseDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal NetAmount { get; set; }
    public decimal TotalWalletBalance { get; set; }
    public List<CategorySummaryDto> ExpenseByCategory { get; set; } = [];
    public List<CategorySummaryDto> IncomeByCategory { get; set; } = [];
}
