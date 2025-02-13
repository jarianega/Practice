using Microsoft.AspNetCore.Mvc;

namespace ApiExample.Controllers;

public class SomeRequestBody
{
    public int AmountOfForecasts { get; set; }
    
    public bool IncludeSummary { get; set; }
}

[ApiController]
[Route("weather-stuff")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    [HttpPost()]
    [Route("forecast")]
    public WeatherForecast[] Foobar([FromBody] SomeRequestBody requestBody)
    {
        return Enumerable.Range(1, requestBody.AmountOfForecasts)
            .Select(value => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(value),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = requestBody.IncludeSummary ?
                    Summaries[Random.Shared.Next(Summaries.Length)] :
                    null
            })
            .ToArray();
    }
}