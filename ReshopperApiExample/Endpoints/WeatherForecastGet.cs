using Ardalis.ApiEndpoints;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ReshopperApiExample.Controllers;

public class WeatherForecastGet : EndpointBaseAsync
    .WithoutRequest
    .WithResult<IEnumerable<WeatherForecastGetResponse>>
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastGet> _logger;
    private readonly IMediator _mediator;

    public WeatherForecastGet(ILogger<WeatherForecastGet> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    [Route("weather-forecasts")]
    [HttpGet]
    public override async Task<IEnumerable<WeatherForecastGetResponse>> HandleAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        await _mediator.Send(new WeatherForecastCommand());
        return Enumerable.Range(1, 5).Select(index => new WeatherForecastGetResponse
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
}