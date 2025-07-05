namespace KnockOutBox.Strategy;

public interface IStrategy
{
    object PublishMessage(
        string eventName, 
        string message, 
        string topicOrExchange
        );
}