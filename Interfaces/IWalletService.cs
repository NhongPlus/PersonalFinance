
using PersonalFinanceAPI.DTOs;

namespace PersonalFinanceAPI.Interfaces;

public interface IWalletService
{
    Task<List<ResponseWalletDto>> GetAllWallet(int userId);

    Task<ResponseWalletDto?> GetWalletAsync(int idWallet, int userId);

    Task<ResponseWalletDto> CreateWalletAsync(
        CreateWalletDto wallet,
        int userId);

    Task<ResponseWalletDto?> UpdateWallet(
        int idWallet,
        UpdateWalletDto wallet,
        int userId);

    Task<bool> DeleteWallet(int idWallet, int userId);
}
