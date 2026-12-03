using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace PersonalFinanceAPI.Controllers;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // 2. Inject Service thông qua Constructor
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    // Task : Bất đồng bộ
    // ActionResult cho phép trả về 200, 401, ...
    // <AuthResponseDto>: Kiểu dữ liệu của Response Body khi thành công.

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto log)
    {
        AuthResponseDto result = await _authService.Login(log);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto reg)
    {
        AuthResponseDto result = await _authService.Register(reg);
        return Ok(result);
    }
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetCurrentUser()
    {
        // User: Đại diện cho danh tính người đang gửi request đã được xác thực.
        // FindFirst(): Tìm Claim đầu tiên có loại tương ứng.
        // ClaimTypes.NameIdentifier: Loại Claim dùng để định danh người dùng.
        // .Value: Lấy giá trị của Claim.
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
        {
            return Unauthorized(); // 401
        }
        // Vì Claims lưu giá trị dưới dạng chuỗi, trong khi User.Id của bạn là int.
        var userId = int.Parse(userIdClaim);

        var result = await _authService.GetCurrentUser(userId);

        return Ok(result);
    }
}
