using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public sealed class NotificationController(INotificationService service) : BaseController
{
    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await service.GetAll(GetCurrentUserId()));
    [HttpGet("unread-count")] public async Task<IActionResult> GetUnreadCount() =>
        Ok(new { Count = await service.GetUnreadCount(GetCurrentUserId()) });
    [HttpPost("{id}/read")] public async Task<IActionResult> MarkAsRead(int id) =>
        await service.MarkAsRead(id, GetCurrentUserId()) ? Ok() : NotFound("Notification not found");
    [HttpPost("generate-budget")]
    public async Task<IActionResult> GenerateBudgetNotifications()
    {
        await service.GenerateBudgetNotifications(GetCurrentUserId());
        return NoContent();
    }
}
