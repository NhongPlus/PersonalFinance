using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.Recurring;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/recurring")]
[Authorize]
public sealed class RecurringTransactionController(IRecurringTransactionService service) : BaseController
{
    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await service.GetAll(GetCurrentUserId()));
    [HttpGet("{id}")] public async Task<IActionResult> GetById(int id)
    {
        var result = await service.GetById(id, GetCurrentUserId());
        return result is null ? NotFound("Recurring transaction not found") : Ok(result);
    }
    [HttpPost] public async Task<IActionResult> Create(CreateRecurringTransactionDto dto)
    {
        var result = await service.Create(dto, GetCurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
    [HttpPatch("{id}/active")] public async Task<IActionResult> SetActive(int id, [FromQuery] bool isActive)
    {
        var result = await service.SetActive(id, isActive, GetCurrentUserId());
        return result is null ? NotFound("Recurring transaction not found") : Ok(result);
    }
    [HttpPost("process-due")]
    public async Task<IActionResult> ProcessDue() => Ok(new { Processed = await service.ProcessDue(GetCurrentUserId()) });
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) =>
        await service.Delete(id, GetCurrentUserId()) ? NoContent() : NotFound("Recurring transaction not found");
}
