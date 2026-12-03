using PersonalFinanceAPI.DTOs;
namespace PersonalFinanceAPI.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> Register(RegisterDto reg);
    Task<AuthResponseDto> Login(LoginDto log);
    Task<UserProfileDto> GetCurrentUser(int userId);
}
// Frontend gửi RegisterDto
//         |
//         v
// Backend kiểm tra Email đã tồn tại chưa
//         |
//         v
// Hash Password
//         |
//         v
// Lưu User vào Database
//         |
//         v
// Tạo JWT Token
//         |
//         v
// Trả AuthResponseDto (chứa token)

