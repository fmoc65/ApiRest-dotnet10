using ApiRest.Configurations;
using ApiRest.Services;
using ApiRest.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging ();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddControllers();

//adicionar string de conexão com o banco de dados
builder.Services.AddDatabaseConfiguration(builder.Configuration); 

builder.Services.AddScoped<IPersonService, PersonServiceImplementation>();

var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();


app.Run();

