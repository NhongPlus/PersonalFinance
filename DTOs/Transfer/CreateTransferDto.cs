using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceAPI.DTOs.Transfer;

public class CreateTransferDto
{
    [Required]
    public int FromWalletId { get; set; }

    [Required]
    public int ToWalletId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999", ErrorMessage = "Số tiền chuyển phải lớn hơn 0.")]
    public decimal Amount { get; set; }
}
