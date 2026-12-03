
namespace PersonalFinanceAPI.Models;

public class Wallet
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public List<Transaction> Transactions { get; set; } = new();

public List<Transfer> SentTransfers { get; set; } = new();
public List<Transfer> ReceivedTransfers { get; set; } = new();
}
