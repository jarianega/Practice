using MediatR;

namespace ReshopperApiExample;

public class WeatherForecastCommandHandler : IRequestHandler<WeatherForecastCommand>
{
    public async Task<Unit> Handle(WeatherForecastCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine("something");
        return Unit.Value;
    }
}