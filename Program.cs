using Microsoft.EntityFrameworkCore;
using SmartCityBackend.Data;
using SmartCityBackend.Hubs;
using SmartCityBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configure Controllers
builder.Services.AddControllers();

// Configure In-Memory Database
builder.Services.AddDbContext<SmartCityDbContext>(options =>
    options.UseInMemoryDatabase("SmartCityDb"));

// Configure SignalR
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS for frontend access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Register Background Simulator Service
builder.Services.AddHostedService<CitySimulatorService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnetcore/openapi
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Map SignalR Hub
app.MapHub<CityDashboardHub>("/cityHub");

app.Run();
