using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Interfaces;

namespace PersonalFinanceAPI.Services;

public sealed class FeatureBackgroundWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<FeatureBackgroundWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var recurringService = scope.ServiceProvider.GetRequiredService<IRecurringTransactionService>();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                var db = scope.ServiceProvider.GetRequiredService<Data.AppDbContext>();

                var userIds = await db.Users
                    .AsNoTracking()
                    .Select(u => u.Id)
                    .ToListAsync(stoppingToken);

                foreach (var userId in userIds)
                {
                    await recurringService.ProcessDue(userId);
                    await notificationService.GenerateBudgetNotifications(userId);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to process recurring transactions or budget notifications.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
