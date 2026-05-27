Console.WriteLine("TestApp starting...");
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Hello from Render!");
Console.WriteLine("TestApp listening...");
app.Run();
