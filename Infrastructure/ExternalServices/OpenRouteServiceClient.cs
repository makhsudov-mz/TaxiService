using Application.Interfaces.Services;

using Domain.Entities;
using Domain.ValueObjects;

using Microsoft.Extensions.Configuration;

namespace Infrastructure.ExternalServices;
public class OpenRouteServiceClient : IRouteApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    public OpenRouteServiceClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenRouteService:ApiKey"];
    }
    public async Task<Route> GetRouteAsync(Coordinate start, Coordinate end)
    {
        var requestUrl = $"https://api.openrouteservice.org/v2/directions/driving-car?api_key=" +
            $"{_apiKey}&start={start.Longitude},{start.Latitude}&end={end.Longitude},{end.Latitude}";
        var response = await _httpClient.GetAsync(requestUrl);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();

        return new Route
        {
            Id = Guid.NewGuid(),
            StartPoint = start,
            EndPoint = end,
            Waypoints = new List<Coordinate> { start, end }, 
            Distance = new Distance { ValueInMetr = 1000 }, 
            Duration = new Duration { ValueInSecond = 600 }   
        };
    }
}