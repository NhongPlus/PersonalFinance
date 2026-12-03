using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public sealed class DashboardController(IDashboardService dashboardService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Get(int month, int year)
    {
        if (month is < 1 or > 12) return BadRequest("Month must be between 1 and 12");
        if (year < 2000) return BadRequest("Invalid year");
        return Ok(await dashboardService.GetDashboard(GetCurrentUserId(), month, year));
    }
}
