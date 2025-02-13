using Ardalis.ApiEndpoints;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ReshopperApiExample.Endpoints;

public class SayHelloGet : EndpointBaseAsync.WithRequest<SayHelloGetRequest>.WithResult<SayHelloGetResponse>
{
    private IMediator _mediator;

    public SayHelloGet(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Route("say-hello")]
    public override async Task<SayHelloGetResponse> HandleAsync([FromQuery] SayHelloGetRequest request, CancellationToken cancellationToken = new CancellationToken())
    {
        var responseMessage = await _mediator.Send(new SayHelloQuery(request.Name));
        return new SayHelloGetResponse(responseMessage);
    }
}