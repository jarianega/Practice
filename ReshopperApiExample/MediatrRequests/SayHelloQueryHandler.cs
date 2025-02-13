using MediatR;

namespace ReshopperApiExample;

public class SayHelloQueryHandler : IRequestHandler<SayHelloQuery,string>
{
    public async Task<string> Handle(SayHelloQuery request, CancellationToken cancellationToken)
    {
        return "Hello " + request.Name;
    }
}