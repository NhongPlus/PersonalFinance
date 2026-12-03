using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Interfaces;
using Microsoft.AspNetCore.Identity;
using PersonalFinanceAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PersonalFinanceAPI.DTOs.User;
using static System.Security.Claims.ClaimTypes;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
namespace PersonalFinanceAPI.Services;
// class có login và register
public class AuthService : IAuthService
{
    // Truy vấn và lưu User vào PostgreSQL
    private readonly AppDbContext _appDbContext;
    // Hash và kiểm tra mật khẩu
    private readonly IPasswordHasher<User> _pass;
    // Đọc cấu hình JWT từ appsettings.json
    private readonly IConfiguration _iconf;

    public AuthService(AppDbContext appDbContext, IPasswordHasher<User> pass, IConfiguration iconf)
    {
        _appDbContext = appDbContext;
        _pass = pass;
        _iconf = iconf;
    }

    public async Task<AuthResponseDto> Login(LoginDto log)
    {
        var user = await _appDbContext.Users
            .FirstOrDefaultAsync(u => u.Email == log.Email);
        // Không phân biệt "sai email" và "sai mật khẩu" để tránh lộ thông tin tài khoản
        if (user == null)
        {
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");
        }
        var result = _pass.VerifyHashedPassword(
            user,
            user.PasswordHash,
            log.Password
        );
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");
        }
        else if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _pass.HashPassword(user, log.Password);
            await _appDbContext.SaveChangesAsync();
            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = token
            };
        }
        else
        {
            var token = GenerateJwtToken(user);
            return new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = token
            };
        }
    }
    private string GenerateJwtToken(User user)
    {
        // 1. Lấy cấu hình JWT
        var issuer = _iconf["Jwt:Issuer"];
        var audience = _iconf["Jwt:Audience"];
        var key = _iconf["Jwt:Key"];

        // 2. Tạo thông tin người dùng trong Token
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName)
        };

        // 3. Tạo khóa bí mật
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key!)
        );

        // 4. Tạo chữ ký
        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        // 5. Tạo JWT
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: credentials
        );

        // 6. Chuyển JWT thành chuỗi
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public async Task<AuthResponseDto> Register(RegisterDto reg)
    {
        var emailExists = await _appDbContext.Users.AnyAsync(u => u.Email == reg.Email);
        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }
        var user = new User
        {
            FullName = reg.FullName,
            Email = reg.Email,
        };
        var passwordHash = _pass.HashPassword(user, reg.Password);
        user.PasswordHash = passwordHash;

        _appDbContext.Users.Add(user);
        await _appDbContext.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        return new AuthResponseDto
        {
            FullName = reg.FullName,
            Email = reg.Email,
            Token = token
        };
    }

    public async Task<UserProfileDto> GetCurrentUser(int userId)
    {
        var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            throw new InvalidOperationException("Not found Account");
        }
        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
        };
    }

    public async Task<UserProfileDto> UpdateProfile(int userId, UpdateProfileDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
        {
            throw new InvalidOperationException("Tên không được để trống.");
        }
        var fullName = dto.FullName.Trim();

        var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            throw new InvalidOperationException("Không tìm thấy tài khoản.");
        }

        user.FullName = fullName;
        await _appDbContext.SaveChangesAsync();

        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };
    }

    public async Task ChangePassword(int userId, ChangePasswordDto dto)
    {
        var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            throw new InvalidOperationException("Không tìm thấy tài khoản.");
        }

        var currentPasswordResult = _pass.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.CurrentPassword);

        if (currentPasswordResult == PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
        }

        var newPasswordResult = _pass.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.NewPassword);

        if (newPasswordResult != PasswordVerificationResult.Failed)
        {
            throw new InvalidOperationException("Mật khẩu mới phải khác mật khẩu hiện tại.");
        }

        user.PasswordHash = _pass.HashPassword(user, dto.NewPassword);
        await _appDbContext.SaveChangesAsync();
    }
}
