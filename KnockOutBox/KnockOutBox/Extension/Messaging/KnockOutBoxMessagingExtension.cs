using KnockOutBox.Configs;
using KnockOutBox.Messaging.RabbitMQ;
using KnockOutBox.Strategy;

namespace KnockOutBox.Extension;

public static class KnockOutBoxMessagingExtension
{
    public static void AddKnockOutBoxRabbitMQ(
        this IServiceCollection services,
        KnockOutBoxRabbitMqOptions options,
        int? publishingMessageIntervalInMinutes = null)
    {
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();
        services.AddTransient<IRabbitMQWorker, RabbitMQPublisher>();

        services.AddHostedService<Worker>(provider =>
        {
            var worker = new Worker(provider, publishingMessageIntervalInMinutes ?? 5);
            worker.SetStrategy(provider.GetRequiredService<IRabbitMQWorker>());
            return worker;
        });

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