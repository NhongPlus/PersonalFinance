using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.DTOs.User;
namespace PersonalFinanceAPI.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> Register(RegisterDto reg);
    Task<AuthResponseDto> Login(LoginDto log);
    Task<UserProfileDto> GetCurrentUser(int userId);
    Task<UserProfileDto> UpdateProfile(int userId, UpdateProfileDto dto);
    Task ChangePassword(int userId, ChangePasswordDto dto);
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

