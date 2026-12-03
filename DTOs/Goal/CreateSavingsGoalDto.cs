using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.Goal;

public class CreateSavingsGoalDto
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999999")]
    public decimal TargetAmount { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal CurrentAmount { get; set; }
    public DateTime? TargetDate { get; set; }
}
