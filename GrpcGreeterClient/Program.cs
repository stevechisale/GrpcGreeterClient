using Grpc.Net.Client;
using GrpcGreeterClient;

Console.WriteLine("=== gRPC Greeter Client ===");
Console.WriteLine("Enter names to send greetings (or 'quit' to exit):");
Console.WriteLine();

using var channel = GrpcChannel.ForAddress("http://localhost:5225");
var client = new Greeter.GreeterClient(channel);

while (true)
{
    Console.Write("Enter name: ");
    var input = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(input) || input.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    
    try
    {
        if (input.StartsWith("bulk ", StringComparison.OrdinalIgnoreCase))
        {
            if (int.TryParse(input[5..], out int count) && count > 0)
            {
                await SendBulkRequests(client, count);
            }
            else
            {
                Console.WriteLine("❌ Invalid bulk count. Use: bulk <number>");
            }
        }
        else
        {
            await SendSingleRequest(client, input);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
    }
    
    Console.WriteLine();
}

Console.WriteLine("Goodbye!");

static async Task SendSingleRequest(Greeter.GreeterClient client, string name)
{
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    var reply = await client.SayHelloAsync(new HelloRequest { Name = name });
    stopwatch.Stop();
    
    Console.WriteLine($"✓ Server response: {reply.Message}");
    Console.WriteLine($"  Response time: {stopwatch.ElapsedMilliseconds}ms");
}

static async Task SendBulkRequests(Greeter.GreeterClient client, int count)
{
    Console.WriteLine($"Sending {count} requests...");
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    
    var tasks = new List<Task<HelloReply>>();
    
    for (int i = 1; i <= count; i++)
    {
        var request = new HelloRequest { Name = $"User{i}" };
        tasks.Add(client.SayHelloAsync(request).ResponseAsync);
    }
    
    var results = await Task.WhenAll(tasks);
    stopwatch.Stop();
    
    Console.WriteLine($"✓ Completed {results.Length} requests in {stopwatch.ElapsedMilliseconds}ms");
    Console.WriteLine($"  Average: {(double)stopwatch.ElapsedMilliseconds / results.Length:F2}ms per request");
    Console.WriteLine($"  Sample response: {results[0].Message}");
}
