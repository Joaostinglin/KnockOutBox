using System;
using System.Threading;
using System.Threading.Tasks;

namespace KnockOutBox;

public class EnqeueEvent : IEnqeueEvent
{
    private readonly KOBContext _context;

    public EnqeueEvent(KOBContext context)
    {
        _context = context;
    }

    public async Task Enqeue(string message, string eventName, CancellationToken cancellationToken)
    {
        _context.Events.Add(new()
        {
            EventName = eventName,
            Message = message
        });

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task Enqeue(string message, string eventName, string topicOrExchange, CancellationToken cancellationToken)
    {
        _context.Events.Add(new()
        {
            EventName = eventName,
            Message = message,
            TopicOrExchange = topicOrExchange
        });

        await _context.SaveChangesAsync(cancellationToken);
    }
}

public interface IEnqeueEvent
{
    Task Enqeue(string message, string eventName, CancellationToken cancellationToken);
    Task Enqeue(string message, string eventName, string topicOrExchange, CancellationToken cancellationToken);
}