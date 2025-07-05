using KnockOutBox.Entity;
using KnockOutBox.Messaging.RabbitMQ;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace KnockOutBox.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IFanoutExchangePublisher _messagesPublisher;
private readonly KOBContext _dbContext;
    
    public WeatherForecastController(ILogger<WeatherForecastController> logger,
        IFanoutExchangePublisher messagesPublisher,
        KOBContext kobContext)
    {
        _logger = logger;
        _messagesPublisher = messagesPublisher;
        _dbContext = kobContext;
    }

    [HttpGet(Name = "publishEvent")]
    public IEnumerable<WeatherForecast> Get()
    {
        _messagesPublisher.Publish("tropa do oruam", "MyExChangeJaozin");
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
    
    [HttpPost]
    public IActionResult Post()
    {
        _dbContext.Events.Add(new Events()
        {
            Id = Guid.NewGuid(),
            EventName = "naminho",
            Message = "ainnn",
            TopicOrExchange = "tooo"
        });

        _dbContext.SaveChanges();
        return Ok();
    }
}