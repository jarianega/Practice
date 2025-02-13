using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

async Task CreateUserAsync(string emailAddress, string name)
{
    Console.WriteLine("Creating user " + name + "...");
    await Task.Delay(3000);
    Console.WriteLine("User created: " + name + " " + emailAddress);
}

// await CreateUserAsync("mail", "navn");

var serviceCollection = new ServiceCollection();
serviceCollection.AddMediatR(typeof(Program).Assembly);
serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(MyBehavior<,>));

var serviceProvider = serviceCollection.BuildServiceProvider();

var mediator = serviceProvider.GetRequiredService<IMediator>();
await mediator.Send(new CreateUserCommand()
{
    EmailAddress = "mail",
    Name = "navn"
});

var response = await mediator.Send(new SayHelloQuery()
{
    Name = "Mathias"
});
Console.WriteLine(response);

public class MyBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        Console.WriteLine("Calling " + request.GetType().Name + " with arguments: " + JsonConvert.SerializeObject(request));
        try
        {
            var result = await next();

            Console.WriteLine("Called " + request.GetType().Name + " with arguments: " + JsonConvert.SerializeObject(request));

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Oh noes in " + request.GetType().Name + " with arguments: " + JsonConvert.SerializeObject(request));
            return default;
        }
    }
}

class CreateUserCommand : IRequest
{
    public string EmailAddress { get; set; }
    public string Name { get; set; }
}

class CreateUserCommandHandler : IRequestHandler<CreateUserCommand>
{
    private readonly IMediator _mediator;

    public CreateUserCommandHandler(
        IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine("Creating user " + request.Name + "...");
        await Task.Delay(100);
        Console.WriteLine("User created: " + request.Name + " " + request.EmailAddress);

        await _mediator.Send(new SayHelloQuery()
        {
            Name = request.Name
        });

        throw new Exception();

        return Unit.Value;
    }
}

class SayHelloQuery : IRequest<string>
{
    public string Name { get; set; }
}

class SayHelloQueryHandler : IRequestHandler<SayHelloQuery, string>
{
    public async Task<string> Handle(SayHelloQuery request, CancellationToken cancellationToken)
    {
        await Task.Delay(100);
        return "Hello " + request.Name;
    }
}