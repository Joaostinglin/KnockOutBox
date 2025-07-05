namespace KnockOutBox.Strategy;

public class KafkaPublisher : IKafkaPublisher
{
    public object PublishMessage(string eventName, string message, string topicOrExchange)
    {
        // return _strategyImplementation.PublishMessage(eventName, message, topicOrExchange);
        return null;
    }
}