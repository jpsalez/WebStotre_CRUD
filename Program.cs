var builder = WebApplication.CreateBuilder();

var app = builder.Build();

app.Map("/", () => "olá web");

app.Run();