using Q10.TaskManager.Infrastructure.Interfaces;
using Q10.TaskManager.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<IConfig, SettingsRepository>();
builder.Services.AddScoped<IConfig, EnvironmentRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var MaxItemsPerPage = app.Configuration["MySettings:MaxItemsPerPage"];

var env1 = app.Configuration["ASPNETCORE_ENVIRONMENT"];
var env2 = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

app.MapControllers();
app.Run();
