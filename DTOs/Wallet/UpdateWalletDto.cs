
namespace PersonalFinanceAPI.DTOs;

public class UpdateWalletDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
