var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


app.MapGet("/", () => "Report Service is running");

app.Run();
