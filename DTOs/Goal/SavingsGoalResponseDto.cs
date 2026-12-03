namespace PersonalFinanceAPI.DTOs.Goal;

public class SavingsGoalResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal PercentCompleted { get; set; }
    public DateTime? TargetDate { get; set; }
    public bool IsCompleted { get; set; }
}
