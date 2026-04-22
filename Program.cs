using WebStore.Data;


var builder = WebApplication.CreateBuilder();

// implementar o resultViewModel -- com intuito de padronizar;
builder.Services.AddControllers().
ConfigureApiBehaviorOptions(options => options.SuppressModelStateInvalidFilter = true); // tira a validação automatica do valid state; obrigatoria implementação manual;
builder.Services.AddDbContext<DataContext>();


var app = builder.Build();



app.MapControllers();

app.Map("/", () => "olá web");

app.Run();