using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.Goal;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/goals")]
[Authorize]
public sealed class SavingsGoalController(ISavingsGoalService service) : BaseController
{
    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await service.GetAll(GetCurrentUserId()));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id)
    {
        var result = await service.GetById(id, GetCurrentUserId());
        return result is null ? NotFound("Goal not found") : Ok(result);
    }
    [HttpPost] public async Task<IActionResult> Create(CreateSavingsGoalDto dto)
    {
        var result = await service.Create(dto, GetCurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPost("{id}/contribute")]
    public async Task<IActionResult> Contribute(int id, [FromQuery] decimal amount)
    {
        var result = await service.Contribute(id, amount, GetCurrentUserId());
        return result is null ? NotFound("Goal not found") : Ok(result);
    }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) =>
        await service.Delete(id, GetCurrentUserId()) ? NoContent() : NotFound("Goal not found");
}
