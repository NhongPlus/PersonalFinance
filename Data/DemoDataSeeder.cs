using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Enums;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Data;

public static class DemoDataSeeder
{
    private const string PrimaryWalletName = "Ví thanh toán Demo";
    private const string SavingsWalletName = "Ví tiết kiệm Demo";

    public static async Task SeedAsync(
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        ILogger logger,
        string email,
        string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var user = await dbContext.Users.SingleOrDefaultAsync(
            existingUser => existingUser.Email == normalizedEmail);

        if (user is null)
        {
            user = new User
            {
                FullName = "Tài khoản Demo",
                Email = normalizedEmail
            };
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
        }

        var alreadySeeded = await dbContext.Wallets.AnyAsync(wallet =>
            wallet.UserId == user.Id && wallet.Name == PrimaryWalletName);

        if (alreadySeeded)
        {
            await transaction.CommitAsync();
            return;
        }

        var hasExistingData =
            await dbContext.Wallets.AnyAsync(wallet => wallet.UserId == user.Id)
            || await dbContext.Transactions.AnyAsync(item => item.UserId == user.Id);

        if (hasExistingData)
        {
            logger.LogWarning(
                "Skipped demo data seeding for {Email}: the configured account already contains data.",
                normalizedEmail);
            await transaction.CommitAsync();
            return;
        }

        var categories = await dbContext.Categories
            .Where(category => category.UserId == null)
            .ToListAsync();
        var categoryIds = categories
            .GroupBy(category => (category.Name, category.Type))
            .ToDictionary(group => group.Key, group => group.First().Id);

        int CategoryId(string name, TransactionType type)
        {
            if (categoryIds.TryGetValue((name, type), out var id))
            {
                return id;
            }

            throw new InvalidOperationException(
                $"System category '{name}' ({type}) is missing; category seeding did not complete.");
        }

        var today = DateTime.UtcNow;
        var primaryWallet = new Wallet
        {
            Name = PrimaryWalletName,
            Balance = 10_000_000m,
            UserId = user.Id
        };
        var savingsWallet = new Wallet
        {
            Name = SavingsWalletName,
            Balance = 20_000_000m,
            UserId = user.Id
        };

        dbContext.Wallets.AddRange(primaryWallet, savingsWallet);
        await dbContext.SaveChangesAsync();

        var foodCategoryId = CategoryId("Ăn uống", TransactionType.Expense);
        var transportCategoryId = CategoryId("Di chuyển", TransactionType.Expense);
        var housingCategoryId = CategoryId("Nhà ở", TransactionType.Expense);
        var billsCategoryId = CategoryId("Hóa đơn", TransactionType.Expense);
        var shoppingCategoryId = CategoryId("Mua sắm", TransactionType.Expense);
        var entertainmentCategoryId = CategoryId("Giải trí", TransactionType.Expense);
        var salaryCategoryId = CategoryId("Lương", TransactionType.Income);
        var businessCategoryId = CategoryId("Kinh doanh", TransactionType.Income);

        var seededTransactions = new List<Transaction>();

        DateTime AtDay(int monthOffset, int day, int hour)
        {
            var month = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc)
                .AddMonths(monthOffset);
            var lastAllowedDay = monthOffset == 0
                ? Math.Min(today.Day, DateTime.DaysInMonth(month.Year, month.Month))
                : DateTime.DaysInMonth(month.Year, month.Month);
            var safeDay = Math.Min(day, lastAllowedDay);
            var safeHour = monthOffset == 0 && day >= today.Day
                ? Math.Min(hour, today.Hour)
                : hour;

            return month.AddDays(safeDay - 1).AddHours(safeHour);
        }

        void AddTransaction(
            string title,
            decimal amount,
            TransactionType type,
            int categoryId,
            int monthOffset,
            int day,
            int hour,
            string note)
        {
            seededTransactions.Add(new Transaction
            {
                Title = title,
                Amount = amount,
                Type = type,
                CategoryId = categoryId,
                WalletId = primaryWallet.Id,
                UserId = user.Id,
                CreateAt = AtDay(monthOffset, day, hour),
                Note = note
            });
        }

        for (var monthOffset = -5; monthOffset <= 0; monthOffset++)
        {
            AddTransaction(
                "Lương tháng",
                25_000_000m,
                TransactionType.Income,
                salaryCategoryId,
                monthOffset,
                1,
                9,
                "Thu nhập mẫu");
            AddTransaction(
                "Tiền thuê nhà",
                8_000_000m,
                TransactionType.Expense,
                housingCategoryId,
                monthOffset,
                2,
                10,
                "Chi phí nhà ở mẫu");
            AddTransaction(
                "Chi tiêu siêu thị",
                2_250_000m,
                TransactionType.Expense,
                foodCategoryId,
                monthOffset,
                4,
                12,
                "Thực phẩm và nhu yếu phẩm");
            AddTransaction(
                "Xăng xe và đi lại",
                650_000m,
                TransactionType.Expense,
                transportCategoryId,
                monthOffset,
                8,
                8,
                "Chi phí di chuyển mẫu");
            AddTransaction(
                "Điện, nước, internet",
                1_150_000m,
                TransactionType.Expense,
                billsCategoryId,
                monthOffset,
                12,
                14,
                "Hóa đơn sinh hoạt mẫu");
            AddTransaction(
                "Mua sắm cá nhân",
                1_600_000m,
                TransactionType.Expense,
                shoppingCategoryId,
                monthOffset,
                17,
                16,
                "Chi tiêu mẫu");
            AddTransaction(
                "Ăn uống cuối tuần",
                900_000m,
                TransactionType.Expense,
                entertainmentCategoryId,
                monthOffset,
                22,
                19,
                "Giải trí mẫu");

            if (monthOffset % 2 == 0)
            {
                AddTransaction(
                    "Thu nhập dự án",
                    4_000_000m,
                    TransactionType.Income,
                    businessCategoryId,
                    monthOffset,
                    25,
                    11,
                    "Thu nhập thêm mẫu");
            }
        }

        foreach (var item in seededTransactions)
        {
            primaryWallet.Balance += item.Type == TransactionType.Income
                ? item.Amount
                : -item.Amount;
        }

        dbContext.Transactions.AddRange(seededTransactions);

        var seededTransfers = new List<Transfer>();
        for (var monthOffset = -5; monthOffset <= 0; monthOffset++)
        {
            const decimal transferAmount = 4_000_000m;
            primaryWallet.Balance -= transferAmount;
            savingsWallet.Balance += transferAmount;
            seededTransfers.Add(new Transfer
            {
                FromWalletId = primaryWallet.Id,
                ToWalletId = savingsWallet.Id,
                Amount = transferAmount,
                CreateAt = AtDay(monthOffset, 26, 17)
            });
        }

        dbContext.Transfers.AddRange(seededTransfers);

        var currentMonth = today.Month;
        var currentYear = today.Year;
        dbContext.Budgets.AddRange(
            new Budget
            {
                UserId = user.Id,
                CategoryId = foodCategoryId,
                LimitAmount = 3_000_000m,
                Month = currentMonth,
                Year = currentYear
            },
            new Budget
            {
                UserId = user.Id,
                CategoryId = housingCategoryId,
                LimitAmount = 8_500_000m,
                Month = currentMonth,
                Year = currentYear
            },
            new Budget
            {
                UserId = user.Id,
                CategoryId = transportCategoryId,
                LimitAmount = 1_000_000m,
                Month = currentMonth,
                Year = currentYear
            },
            new Budget
            {
                UserId = user.Id,
                CategoryId = billsCategoryId,
                LimitAmount = 1_500_000m,
                Month = currentMonth,
                Year = currentYear
            });

        dbContext.SavingsGoals.AddRange(
            new SavingsGoal
            {
                UserId = user.Id,
                Name = "Quỹ du lịch",
                TargetAmount = 30_000_000m,
                CurrentAmount = 18_000_000m,
                TargetDate = DateTime.SpecifyKind(today.Date.AddMonths(6), DateTimeKind.Utc)
            },
            new SavingsGoal
            {
                UserId = user.Id,
                Name = "Quỹ dự phòng",
                TargetAmount = 50_000_000m,
                CurrentAmount = 32_000_000m,
                TargetDate = DateTime.SpecifyKind(today.Date.AddMonths(12), DateTimeKind.Utc)
            });

        dbContext.RecurringTransactions.Add(new RecurringTransaction
        {
            UserId = user.Id,
            WalletId = primaryWallet.Id,
            CategoryId = housingCategoryId,
            Title = "Tiền thuê nhà hàng tháng",
            Amount = 8_000_000m,
            Type = TransactionType.Expense,
            Frequency = RecurringFrequency.Monthly,
            NextOccurrence = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc)
                .AddMonths(1)
                .AddDays(1),
            IsActive = true,
            Note = "Giao dịch định kỳ mẫu"
        });

        dbContext.Notifications.AddRange(
            new Notification
            {
                UserId = user.Id,
                Title = "Chào mừng đến với Personal Finance",
                Message = "Đây là tài khoản demo với dữ liệu tài chính giả lập.",
                IsRead = false,
                CreatedAt = today
            },
            new Notification
            {
                UserId = user.Id,
                Title = "Mục tiêu tiết kiệm",
                Message = "Bạn đang tiến gần hơn tới mục tiêu quỹ du lịch.",
                IsRead = true,
                CreatedAt = today.AddDays(-2)
            });

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
        logger.LogInformation("Seeded demo finance data for {Email}.", normalizedEmail);
    }
}
