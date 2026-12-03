using System;
using System.IO;
using PersonalFinanceAPI.Enums;
namespace PersonalFinanceAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        // UserId == null: Danh mục hệ thống.
        // UserId != null: Danh mục do người dùng tạo.
        public int? UserId { get; set; }
        public User User { get; set; } = null!;
        public TransactionType Type { get; set; }
        public List<Transaction> Transactions { get; set; } = new();
        public List<Budget> Budgets { get; set; } = new();
    }
}
