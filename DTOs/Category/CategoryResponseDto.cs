namespace PersonalFinanceAPI.DTOs.Category;

using System.ComponentModel.DataAnnotations;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public bool IsSystem { get; set; }
}
