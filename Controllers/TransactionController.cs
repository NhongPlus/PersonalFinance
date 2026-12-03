
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI.DTOs.Common;
using PersonalFinanceAPI.DTOs.Transaction;
using PersonalFinanceAPI.Controllers.Base;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionController : BaseController
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // 1. Lấy tất cả giao dịch, có phân trang: ?page=1&pageSize=20&sortBy=date&sortDesc=true
    [HttpGet]
    public async Task<IActionResult> GetAllTransactions([FromQuery] PagingQueryDto paging)
    {
        var userId = GetCurrentUserId();

        var transactions = await _transactionService.GetAllTransactions(userId, paging);

        return Ok(transactions);
    }

    // 2. Lấy giao dịch theo ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransactionById(int id)
    {
        var userId = GetCurrentUserId();

        var transaction = await _transactionService.GetTransactionById(id, userId);

        if (transaction == null)
            return NotFound("Transaction not found");

        return Ok(transaction);
    }

    // 3. Lọc giao dịch, có phân trang và sắp xếp
    [HttpGet("filter")]
    public async Task<IActionResult> FilterTransactions(
        [FromQuery] FilterTransactionDto filter)
    {
        var userId = GetCurrentUserId();

        var transactions = await _transactionService.FilterTransactions(userId, filter);

        return Ok(transactions);
    }

    // 4. Lấy giao dịch theo danh mục
    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetTransactionsByCategory(int categoryId)
    {
        var userId = GetCurrentUserId();

        var transactions = await _transactionService.GetTransactionsByCategory(
            categoryId,
            userId
        );

        return Ok(transactions);
    }

    // 5. Lấy giao dịch theo tháng
    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthlyTransactions(int month, int year)
    {
        if (month < 1 || month > 12)
            return BadRequest("Month must be between 1 and 12");

        if (year < 1)
            return BadRequest("Invalid year");

        var userId = GetCurrentUserId();

        var transactions = await _transactionService.GetMonthlyTransactions(
            userId,
            month,
            year
        );

        return Ok(transactions);
    }

    // 7. Tạo giao dịch
    [HttpPost]
    public async Task<IActionResult> CreateTransaction(
        [FromBody] CreateTransactionDto transaction)
    {
        var userId = GetCurrentUserId();

        var result = await _transactionService.CreateTransaction(
            transaction,
            userId
        );

        return CreatedAtAction(
            nameof(GetTransactionById),
            new { id = result.Id },
            result
        );
    }

    // 8. Cập nhật giao dịch
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTransaction(
        int id,
        [FromBody] UpdateTransactionDto transaction)
    {
        var userId = GetCurrentUserId();

        var result = await _transactionService.UpdateTransaction(
            id,
            transaction,
            userId
        );

        if (result == null)
            return NotFound("Transaction not found");

        return Ok(result);
    }

    // 9. Xóa giao dịch
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var userId = GetCurrentUserId();

        var result = await _transactionService.DeleteTransaction(id, userId);

        if (!result)
            return NotFound("Transaction not found");

        return NoContent();
    }

    [HttpGet("export/csv")]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] int month,
        [FromQuery] int year)
    {
        if (month < 1 || month > 12) return BadRequest("Month must be between 1 and 12");
        if (year < 2000) return BadRequest("Invalid year");

        var transactions = await _transactionService.GetMonthlyTransactions(
            GetCurrentUserId(), month, year);

        var lines = new List<string> { "Id,Title,Amount,Type,CategoryId,WalletId,Note,CreateAt" };
        lines.AddRange(transactions.Select(t =>
        {
            var note = (t.Note ?? "").Replace("\"", "\"\"");
            var title = t.Title.Replace("\"", "\"\"");
            return $"{t.Id},\"{title}\",{t.Amount},{t.Type},{t.CategoryId},{t.WalletId},\"{note}\",{t.CreateAt:O}";
        }));

        return File(System.Text.Encoding.UTF8.GetPreamble()
            .Concat(System.Text.Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines)))
            .ToArray(), "text/csv", $"transactions-{year}-{month:00}.csv");
    }
}
