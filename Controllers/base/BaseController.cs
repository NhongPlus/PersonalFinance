using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PersonalFinanceAPI.Controllers.Base;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException();
        }

        return userId;
    }
}