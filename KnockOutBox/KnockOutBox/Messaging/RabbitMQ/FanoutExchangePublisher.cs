using System.Text;
using RabbitMQ.Client;

namespace KnockOutBox.Messaging.RabbitMQ;

public class FanoutExchangePublisher: IFanoutExchangePublisher
{
    private readonly IModel _channel;
    private const string ExchangeName = "fanout_logs";

    public FanoutExchangePublisher(IModel channel)
    {
        _channel = channel;
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Fanout); // acho que nao precisa disso.. ver depois
    }

    public void Publish(string message, string exchangeName)
    {
        var body = Encoding.UTF8.GetBytes(message);
        _channel.BasicPublish(
            exchange: exchangeName,
            routingKey: "", // Ignorado para fanout
            basicProperties: null,
            body: body);
        Console.WriteLine($" [x] Sent '{message}'");
    }
}