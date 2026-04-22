using WebStore.Data;


var builder = WebApplication.CreateBuilder();


builder.Services.AddControllers();
builder.Services.AddDbContext<DataContext>();


var app = builder.Build();



app.MapControllers();

app.Map("/", () => "olá web");

app.Run();