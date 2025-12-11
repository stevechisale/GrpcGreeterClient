using Grpc.Core;
using GrpcGreeterServer;

namespace GrpcGreeterServer.Services;

public class GreeterService : Greeter.GreeterBase
{
    private readonly ILogger<GreeterService> _logger;
    private readonly string[] _responses;

    public GreeterService(ILogger<GreeterService> logger)
    {
        _logger = logger;
        _responses = new[]
        {
            "Hello {0}! Welcome to gRPC!",
            "Greetings, {0}! Nice to meet you!",
            "Hi there, {0}! How are you doing?",
            "Hey {0}! Thanks for using our gRPC service!",
            "Good day, {0}! Hope you're having a great time!"
        };
    }

    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        _logger.LogInformation("Received greeting request for: {Name}", request.Name);
        
        var random = new Random();
        var template = _responses[random.Next(_responses.Length)];
        var message = string.Format(template, request.Name);

        return Task.FromResult(new HelloReply
        {
            Message = message
        });
    }
}