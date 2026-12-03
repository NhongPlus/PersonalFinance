using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.User;
using PersonalFinanceAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : BaseController
{
    private readonly IAuthService _authService;

    public UserController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPut("profile")]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(UpdateProfileDto dto)
    {
        var result = await _authService.UpdateProfile(GetCurrentUserId(), dto);
        return Ok(result);
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        await _authService.ChangePassword(GetCurrentUserId(), dto);
        return NoContent();
    }
}