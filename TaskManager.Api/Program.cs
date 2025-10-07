using Q10.TaskManager.Infrastructure.Interfaces;
using Q10.TaskManager.Infrastructure.Repositories;
using TaskManager.Api.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddMemoryCache(); // Agregar el servicio de MemoryCache
builder.Services.AddScoped<IConfig, EnvironmentRepository>();
builder.Services.AddServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfiguration();
}

app.UseHttpsRedirection();

var MaxItemsPerPage = app.Configuration["MySettings:MaxItemsPerPage"];

var env1 = app.Configuration["ASPNETCORE_ENVIRONMENT"];
var env2 = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

app.MapControllers();
app.Run();
