using MediatR;

namespace ReshopperApiExample;

public class SayHelloQuery : IRequest<string>
{
    public string Name { get; set; }

    public SayHelloQuery(string name)
    {
        Name = name;
    }
}