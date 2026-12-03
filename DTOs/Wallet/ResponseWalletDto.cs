public class ResponseWalletDto
// dữ liệu mà Backend trả về cho Frontend sau khi đăng ký hoặc đăng nhập thành công.
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; } 
}