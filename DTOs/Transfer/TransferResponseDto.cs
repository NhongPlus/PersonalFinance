namespace PersonalFinanceAPI.DTOs.Transfer;

public class TransferResponseDto
{
    public int Id { get; set; }
    public int FromWalletId { get; set; }
    public int ToWalletId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreateAt { get; set; }
}
