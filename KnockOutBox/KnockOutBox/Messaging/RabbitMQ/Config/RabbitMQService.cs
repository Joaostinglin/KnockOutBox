using System.Text;
using KnockOutBox.Configs;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace KnockOutBox.Messaging.RabbitMQ;

public class RabbitMQService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMQService(KnockOutBoxRabbitMqOptions options)
    {
        var factory = new ConnectionFactory()
        {
            HostName = options.HostName,
            Port = options.Port,
            UserName = options.UserName,
            Password = options.Password,
            VirtualHost = options.VirtualHost
        };
        
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public IModel GetChannel() => _channel;

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}


//Not used so far;
public class FanoutExchangeConsumer
{
    private readonly IModel _channel;
    private const string ExchangeName = "fanout_logs";

    public FanoutExchangeConsumer(IModel channel)
    {
        _channel = channel;
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Fanout);
        
        var queueName = _channel.QueueDeclare().QueueName;
        _channel.QueueBind(queue: queueName,
            exchange: ExchangeName,
            routingKey: ""); // Ignorado para fanout

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($" [x] Received '{message}'");
        };
        
        _channel.BasicConsume(queue: queueName,
            autoAck: true,
            consumer: consumer);
    }
}
