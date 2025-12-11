using GrpcGreeterServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add gRPC services
builder.Services.AddGrpc();

var app = builder.Build();

// Configure gRPC service
app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

// Configure to run on HTTP (for development)
app.Urls.Add("http://localhost:5225");

app.Run();