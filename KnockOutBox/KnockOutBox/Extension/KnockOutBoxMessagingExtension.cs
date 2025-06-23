using KnockOutBox.Configs;
using KnockOutBox.Messaging.RabbitMQ;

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
    }

    public static void AddKnockOutBoxKafka(
        this IServiceCollection services,
        KnockOutBoxKafkaOptions options)
    {
        //TODO: Implement this;
    }
}