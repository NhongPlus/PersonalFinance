using PersonalFinanceAPI.DTOs.Goal;

namespace PersonalFinanceAPI.Interfaces;

public interface ISavingsGoalService
{
    Task<List<SavingsGoalResponseDto>> GetAll(int userId);
    Task<SavingsGoalResponseDto?> GetById(int id, int userId);
    Task<SavingsGoalResponseDto> Create(CreateSavingsGoalDto dto, int userId);
    Task<SavingsGoalResponseDto?> Contribute(int id, decimal amount, int userId);
    Task<bool> Delete(int id, int userId);
}
