public class AuthResponseDto
// dữ liệu mà Backend trả về cho Frontend sau khi đăng ký hoặc đăng nhập thành công.
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}