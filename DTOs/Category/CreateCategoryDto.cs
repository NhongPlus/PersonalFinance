namespace PersonalFinanceAPI.DTOs.Category;

using System.ComponentModel.DataAnnotations;
using PersonalFinanceAPI.Enums;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Tên đăng nhập không được để trống.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
}
