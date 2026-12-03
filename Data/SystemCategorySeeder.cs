using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Data;

public static class SystemCategorySeeder
{
    private static readonly (string Name, TransactionType Type)[] DefaultCategories =
    [
        ("Ăn uống", TransactionType.Expense),
        ("Di chuyển", TransactionType.Expense),
        ("Nhà ở", TransactionType.Expense),
        ("Mua sắm", TransactionType.Expense),
        ("Hóa đơn", TransactionType.Expense),
        ("Sức khỏe", TransactionType.Expense),
        ("Giải trí", TransactionType.Expense),
        ("Giáo dục", TransactionType.Expense),
        ("Khác", TransactionType.Expense),
        ("Lương", TransactionType.Income),
        ("Thưởng", TransactionType.Income),
        ("Đầu tư", TransactionType.Income),
        ("Kinh doanh", TransactionType.Income),
        ("Khác", TransactionType.Income)
    ];

    public static async Task SeedAsync(AppDbContext dbContext)
    {
        var existingCategories = await dbContext.Categories
            .Where(category => category.UserId == null)
            .Select(category => new { category.Name, category.Type })
            .ToListAsync();

        var existingCategoryKeys = existingCategories
            .Select(category => (category.Name, category.Type))
            .ToHashSet();

        var missingCategories = DefaultCategories
            .Where(category => !existingCategoryKeys.Contains(category))
            .Select(category => new Category
            {
                Name = category.Name,
                Type = category.Type
            })
            .ToArray();

        if (missingCategories.Length == 0)
        {
            return;
        }

        dbContext.Categories.AddRange(missingCategories);
        await dbContext.SaveChangesAsync();
    }
}
