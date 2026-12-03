using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Controllers.Base;
using PersonalFinanceAPI.DTOs.Transfer;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransferController : BaseController
{
    private readonly ITransferService _transferService;

    public TransferController(ITransferService transferService)
    {
        _transferService = transferService;
    }

    // GET: api/Transfer
    [HttpGet]
    public async Task<IActionResult> GetTransfers()
    {
        var userId = GetCurrentUserId();

        var transfers = await _transferService.GetTransfers(userId);

        return Ok(transfers);
    }

    // GET: api/Transfer/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransferById(int id)
    {
        var userId = GetCurrentUserId();

        var transfer = await _transferService.GetTransferById(id, userId);

        if (transfer is null)
            return NotFound("Transfer not found");

        return Ok(transfer);
    }

    // POST: api/Transfer
    [HttpPost]
    public async Task<IActionResult> CreateTransfer([FromBody] CreateTransferDto dto)
    {
        var userId = GetCurrentUserId();

        var result = await _transferService.CreateTransfer(dto, userId);

        return CreatedAtAction(
            nameof(GetTransferById),
            new { id = result.Id },
            result
        );
    }

    // DELETE: api/Transfer/{id}
    // Chuyển tiền không sửa được, chỉ có thể hoàn tác bằng cách xóa
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransfer(int id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _transferService.DeleteTransfer(id, userId);

        if (!deleted)
            return NotFound("Transfer not found");

        return NoContent();
    }
}
