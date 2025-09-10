using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;


namespace Application.UseCases;
public class BuildRouteUseCase
{
    private readonly IRouteApiClient _routeApiClient;
    private readonly IRouteRepository _routeRepository;
    public BuildRouteUseCase(IRouteApiClient routeApiClient, IRouteRepository routeRepository)
    {
        _routeApiClient = routeApiClient;
        _routeRepository = routeRepository;
    }
    public async Task<RouteResponseDto> ExecuteAsync(RouteRequestDto request)
    {
        var route = await _routeApiClient.GetRouteAsync(request.StartPoint, request.EndPoint);

        await _routeRepository.SaveAsync(route);

        return new RouteResponseDto
        {
            Waypoints = route.Waypoints,
            Distance = route.Distance.ValueInMetr,
            Duration = route.Duration.ValueInSecond
        };
    }
}
