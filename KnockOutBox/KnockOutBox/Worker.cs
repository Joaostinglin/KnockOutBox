using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KnockOutBox.Entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace KnockOutBox;

public class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    //TODO: Add rabbitMQ dependency commit 2

    public Worker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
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
                        .Where(e => e.PublishedAt == null)
                        .ToList();

                    await UpdateEventEntity(stoppingToken, pendingMessage, context);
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
                message.PublishedAt = DateTime.UtcNow;
                context.Events.Update(message);
                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}