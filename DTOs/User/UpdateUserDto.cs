public class UpdateUserDto
// dữ liệu mà Backend trả về cho Frontend sau khi đăng ký hoặc đăng nhập thành công.
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}