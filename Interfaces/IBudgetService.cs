using PersonalFinanceAPI.DTOs.Budget;

namespace PersonalFinanceAPI.Interfaces;

public interface IBudgetService
{
    Task<List<BudgetResponseDto>> GetBudgets(int userId, int month, int year);

    Task<BudgetResponseDto?> GetBudgetById(int id, int userId);

    Task<BudgetResponseDto> CreateBudget(CreateBudgetDto dto, int userId);

    Task<BudgetResponseDto?> UpdateBudget(int id, UpdateBudgetDto dto, int userId);

    Task<bool> DeleteBudget(int id, int userId);
}
