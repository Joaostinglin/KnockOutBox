using KnockOutBox.Messaging.RabbitMQ;
using Microsoft.AspNetCore.Mvc;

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

    public WeatherForecastController(ILogger<WeatherForecastController> logger,
        IFanoutExchangePublisher messagesPublisher)
    {
        _logger = logger;
        _messagesPublisher = messagesPublisher;
    }

    [HttpGet(Name = "GetWeatherForecast")]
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
}