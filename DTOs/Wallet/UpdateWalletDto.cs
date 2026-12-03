
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs;

public class UpdateWalletDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}
