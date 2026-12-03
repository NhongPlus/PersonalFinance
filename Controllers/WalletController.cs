using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace PersonalFinanceAPI.Controllers;
using System.Security.Claims;
using PersonalFinanceAPI.Controllers.Base;

[Route("api/[controller]")]
public class WalletController : BaseController
{
    private readonly IWalletService _walletService;

    // 2. Inject Service thông qua Constructor
    public WalletController(IWalletService walletService)
    {
        _walletService = walletService;
    }
 
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetCurrentUserId();

        var wallets = await _walletService.GetAllWallet(userId);

        return Ok(wallets);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetCurrentUserId();

        var wallet = await _walletService.GetWalletAsync(id, userId);

        if (wallet == null)
            return NotFound();

        return Ok(wallet);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateWalletDto wallet)
    {
        var userId = GetCurrentUserId();

        var result = await _walletService.CreateWalletAsync(wallet, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateWalletDto wallet)
    {
        var userId = GetCurrentUserId();

        var result = await _walletService.UpdateWallet(id, wallet, userId);

        if (result == null)
        {
            return NotFound("Wallet not found");
        }

        return Ok(result);
    }
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();

        var result = await _walletService.DeleteWallet(id, userId);

        if (!result)
        {
            return NotFound("Wallet not found");
        }

        return NoContent();
    }
}
