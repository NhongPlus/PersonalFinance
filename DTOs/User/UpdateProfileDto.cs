using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.User;

public class UpdateProfileDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;
}
