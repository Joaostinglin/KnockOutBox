using KnockOutBox.Configs;
using KnockOutBox.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace KnockOutBox.Extension;

public static class KnockOutBoxMessagingExtension
{
    public static void AddKnockOutBoxRabbitMQ(
        this IServiceCollection services,
        KnockOutBoxRabbitMqOptions options)
    {
        services.AddTransient<IFanoutExchangePublisher>(provider => 
        {
            var rabbitService = provider.GetRequiredService<RabbitMQService>();
            var channel = rabbitService.GetChannel();
            return new FanoutExchangePublisher(channel);
        });
        
        services.AddSingleton<RabbitMQService>(x => new RabbitMQService(options));
        
        // services.AddTransient<FanoutExchangePublisher>();
    }
}