using KnockOutBox.Entity;
using KnockOutBox.Strategy;

namespace KnockOutBox;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private IStrategy _strategy;
    private int _publishingMessageIntervalInMinutes;

    public Worker(
        IServiceProvider serviceProvider,
        int publishingMessageIntervalInMinutes)
    {
        _serviceProvider = serviceProvider;
        _publishingMessageIntervalInMinutes = publishingMessageIntervalInMinutes;
    }

    public void SetStrategy(IStrategy strategy)
    {
        _strategy = strategy;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    var context = scope.ServiceProvider.GetRequiredService<KOBContext>();
                    var enqueueEvent = scope.ServiceProvider.GetRequiredService<IEnqeueEvent>();

                    var pendingMessage = context.Events
                        .Where(e => e.PublishedAtUtc == null
                                    && e.CreatedAtUtc <= DateTime.UtcNow.AddMinutes(5))
                        .OrderBy(e => e.CreatedAtUtc)
                        .Take(30)
                        .ToList();

                    foreach (var message in pendingMessage)
                    {
                        _strategy.PublishMessage(message.Message, message.EventName, "");
                        await UpdateEventEntity(stoppingToken, message, context);
                    }
                }
                catch (Exception ex)
                {
                    // _logger.LogError(ex, "Erro durante o processamento");
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(_publishingMessageIntervalInMinutes), stoppingToken);
        }

        async Task UpdateEventEntity(
            CancellationToken cancellationToken,
            Events pendingMessage,
            KOBContext context)
        {
            pendingMessage.PublishedAtUtc = DateTime.UtcNow;
            context.Events.Update(pendingMessage);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}