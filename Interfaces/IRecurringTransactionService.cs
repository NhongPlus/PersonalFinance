using PersonalFinanceAPI.DTOs.Recurring;

namespace PersonalFinanceAPI.Interfaces;

public interface IRecurringTransactionService
{
    Task<List<RecurringTransactionResponseDto>> GetAll(int userId);
    Task<RecurringTransactionResponseDto?> GetById(int id, int userId);
    Task<RecurringTransactionResponseDto> Create(CreateRecurringTransactionDto dto, int userId);
    Task<RecurringTransactionResponseDto?> SetActive(int id, bool isActive, int userId);
    Task<bool> Delete(int id, int userId);
    Task<int> ProcessDue(int userId);
}
