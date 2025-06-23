using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KnockOutBox.Entity;
using KnockOutBox.Messaging.RabbitMQ;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace KnockOutBox;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IFanoutExchangePublisher _fanoutExchangePublisher;

    public Worker(IServiceProvider serviceProvider, IFanoutExchangePublisher fanoutExchangePublisher)
    {
        _serviceProvider = serviceProvider;
        _fanoutExchangePublisher = fanoutExchangePublisher;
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
                                    && e.CreatedAtUtc <= DateTime.UtcNow.AddMinutes(-5))
                        .OrderBy(e => e.CreatedAtUtc)
                        .Take(30)
                        .ToList();

                        await UpdateEventEntity(stoppingToken, @pendingMessage, context);
                }
                catch (Exception ex)
                {
                    // _logger.LogError(ex, "Erro durante o processamento");
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        async Task UpdateEventEntity(
            CancellationToken cancellationToken,
            List<Events> pendingMessage,
            KOBContext context)
        {
            foreach (var message in pendingMessage)
            {
                message.PublishedAtUtc = DateTime.UtcNow;
                context.Events.Update(message);
                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}