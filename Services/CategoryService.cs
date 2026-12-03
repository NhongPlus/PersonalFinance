using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs.Category;
using PersonalFinanceAPI.Interfaces;
using PersonalFinanceAPI;
using PersonalFinanceAPI.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PersonalFinanceAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _appDbContext;

    public CategoryService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto Category, int userId)
    {
        var duplicate = await _appDbContext.Categories
            .AnyAsync(w => w.UserId == userId && w.Name == Category.Name);

        if (duplicate)
            throw new InvalidOperationException("Danh mục này đã tồn tại.");

        var newCategory = new Category
        {
            UserId = userId,
            Name = Category.Name,
            Type = Category.Type,
        };
        _appDbContext.Categories.Add(newCategory);
        await _appDbContext.SaveChangesAsync();
        return new CategoryResponseDto
        {
            Id = newCategory.Id,
            Name = newCategory.Name,
            Type = newCategory.Type,
            IsSystem = newCategory.UserId == null
        };
    }
    public async Task<List<CategoryResponseDto>> GetAllCategory(int userId)
    {
        var category = await _appDbContext.Categories.Where(w => w.UserId == userId || w.UserId == null).ToListAsync();

        return category.Select(category => new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            IsSystem = category.UserId == null
        }).ToList();
    }
    public async Task<CategoryResponseDto?> GetCategoryAsync(int idCategory, int userId)
    {
        var category = await _appDbContext.Categories.FirstOrDefaultAsync(
            category => category.Id == idCategory
                && (category.UserId == userId || category.UserId == null));

        if (category is null)
            return null;

        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            IsSystem = category.UserId == null
        };
    }
    public async Task<CategoryResponseDto?> UpdateCategory(int idCategory, UpdateCategoryDto Category, int userId)
    {
        var category = await _appDbContext.Categories.FirstOrDefaultAsync(w => w.UserId == userId && w.Id == idCategory);
        if (category is null)
            return null;

        category.UserId = userId;
        category.Name = Category.Name;
        category.Type = Category.Type;


        await _appDbContext.SaveChangesAsync();
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            IsSystem = category.UserId == null
        };
    }

    public async Task<bool> DeleteCategory(int idCategory, int userId)
    {
        // 1. Tìm danh mục thuộc user hiện tại
        var category = await _appDbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == idCategory && c.UserId == userId);

        if (category is null)
            return false;

        // 2. Kiểm tra danh mục có đang được sử dụng trong Transaction không
        var hasTransactions = await _appDbContext.Transactions
            .AnyAsync(t => t.CategoryId == idCategory);

        if (hasTransactions)
            return false;

        // 3. Kiểm tra danh mục có đang được sử dụng trong Budget không
        var hasBudgets = await _appDbContext.Budgets
            .AnyAsync(b => b.CategoryId == idCategory);

        if (hasBudgets)
            return false;

        // 4. Xóa danh mục
        _appDbContext.Categories.Remove(category);

        // 5. Lưu thay đổi vào database
        await _appDbContext.SaveChangesAsync();

        return true;
    }
}