using System;
using System.IO;
namespace PersonalFinanceAPI.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public List<Wallet> Wallets { get; set; } = new();
    public List<Budget> Budgets { get; set; } = new();

}
