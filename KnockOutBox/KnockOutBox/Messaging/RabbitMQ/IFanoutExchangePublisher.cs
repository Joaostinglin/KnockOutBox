namespace KnockOutBox.Messaging.RabbitMQ;

public interface IFanoutExchangePublisher
{
    void Publish(string message, string exchangeName);
}