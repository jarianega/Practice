namespace ReshopperApiExample.Endpoints;

public class SayHelloGetResponse
{
    public string ResponseMessage { get; set; }
    
    public SayHelloGetResponse(string responseMessage)
    {
        ResponseMessage = responseMessage;
    }
}