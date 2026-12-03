using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.Budget;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetController : BaseController
{
    private readonly IBudgetService _budgetService;

    public BudgetController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    // GET: api/Budget?month=12&year=2026
    [HttpGet]
    public async Task<IActionResult> GetBudgets([FromQuery] int month, [FromQuery] int year)
    {
        if (month < 1 || month > 12)
            return BadRequest("Month must be between 1 and 12");

        if (year < 2000)
            return BadRequest("Invalid year");

        var userId = GetCurrentUserId();

        var budgets = await _budgetService.GetBudgets(userId, month, year);

        return Ok(budgets);
    }

    // GET: api/Budget/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBudgetById(int id)
    {
        var userId = GetCurrentUserId();

        var budget = await _budgetService.GetBudgetById(id, userId);

        if (budget is null)
            return NotFound("Budget not found");

        return Ok(budget);
    }

    // POST: api/Budget
    [HttpPost]
    public async Task<IActionResult> CreateBudget([FromBody] CreateBudgetDto dto)
    {
        var userId = GetCurrentUserId();

        var result = await _budgetService.CreateBudget(dto, userId);

        return CreatedAtAction(
            nameof(GetBudgetById),
            new { id = result.Id },
            result
        );
    }

    // PUT: api/Budget/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBudget(int id, [FromBody] UpdateBudgetDto dto)
    {
        var userId = GetCurrentUserId();

        var result = await _budgetService.UpdateBudget(id, dto, userId);

        if (result is null)
            return NotFound("Budget not found");

        return Ok(result);
    }

    // DELETE: api/Budget/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBudget(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _budgetService.DeleteBudget(id, userId);

        if (!deleted)
            return NotFound("Budget not found");

        return NoContent();
    }
}
