using KnockOutBox.Messaging.RabbitMQ;

namespace KnockOutBox.Strategy;

public class RabbitMQPublisher : IRabbitMQWorker
{
    private readonly IFanoutExchangePublisher _fanoutExchangePublisher;

    public RabbitMQPublisher(IFanoutExchangePublisher fanoutExchangePublisher)
    {
        _fanoutExchangePublisher = fanoutExchangePublisher;
    }

    public object PublishMessage(string eventName, string message, string topicOrExchange)
    {
        throw new NotImplementedException();
    }
}