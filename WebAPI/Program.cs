using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.UseCases;

using Infrastructure.Data;
using Infrastructure.ExternalServices;
using Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient<IRouteApiClient, OpenRouteServiceClient>();
builder.Services.AddScoped<BuildRouteUseCase>();
builder.Services.AddScoped<IDriverOptimizationService, OptimizeDriverPositionUseCase>();
builder.Services.AddScoped<GetTripHistoryUseCase>();
builder.Services.AddScoped<IGeoZoneService, CheckGeoZoneUseCase>();
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IDriverRepository, DriverRepository>();
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<IGeoZoneRepository, GeoZoneRepository>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
