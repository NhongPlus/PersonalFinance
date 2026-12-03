using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.DTOs.Category;

namespace PersonalFinanceAPI.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryResponseDto>> GetAllCategory(int userId);

    Task<CategoryResponseDto?> GetCategoryAsync(int idCategory, int userId);

    Task<CategoryResponseDto> CreateCategoryAsync(
        CreateCategoryDto Category,
        int userId);

    Task<CategoryResponseDto?> UpdateCategory(
        int idCategory,
        UpdateCategoryDto Category,
        int userId);

    Task<bool> DeleteCategory(int idCategory, int userId);
}
