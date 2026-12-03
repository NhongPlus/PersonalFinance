using PersonalFinanceAPI.DTOs.Common;
using PersonalFinanceAPI.DTOs.Transaction;

namespace PersonalFinanceAPI.Interfaces;

public interface ITransactionService
{
    Task<PagedResultDto<TransactionResponseDto>> GetAllTransactions(int userId, PagingQueryDto paging);

    Task<PagedResultDto<TransactionResponseDto>> FilterTransactions(int userId, FilterTransactionDto filter);

    Task<List<TransactionResponseDto>> GetTransactionsByCategory(int category, int userId);

    Task<List<TransactionResponseDto>> GetMonthlyTransactions(int userId, int month, int year);

    Task<TransactionResponseDto?> GetTransactionById(int idTran, int userId);

    Task<TransactionResponseDto> CreateTransaction(
        CreateTransactionDto trans,
        int userId);

    Task<TransactionResponseDto?> UpdateTransaction(
        int idTran,
        UpdateTransactionDto trans,
        int userId);

    Task<bool> DeleteTransaction(int idTran, int userId);
}
