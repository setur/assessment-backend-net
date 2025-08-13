var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


app.MapGet("/", () => "Service is running");

app.Run();
