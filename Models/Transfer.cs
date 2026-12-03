namespace PersonalFinanceAPI.Models;

public class Transfer
{
    public int Id { get; set; }

    public int FromWalletId { get; set; }
    public Wallet FromWallet { get; set; } = null!;

    public int ToWalletId { get; set; }
    public Wallet ToWallet { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime CreateAt { get; set; }
}