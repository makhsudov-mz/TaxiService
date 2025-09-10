using Application.DTOs.Responses;
using Application.Interfaces.Repositories;

namespace Application.UseCases;
public class GetTripHistoryUseCase
{
    private readonly ITripRepository _tripRepository;
    private readonly IRouteRepository _routeRepository;
    public GetTripHistoryUseCase(ITripRepository tripRepository, IRouteRepository routeRepository)
    {
        _tripRepository = tripRepository;
        _routeRepository = routeRepository;
    }
    public async Task<RouteResponseDto> ExecuteAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetByIdAsync(tripId);
        var route = await _routeRepository.GetByIdAsync(trip.RouteId);
        return new RouteResponseDto
        {
            Waypoints = route.Waypoints,
            Distance = route.Distance.ValueInMetr,
            Duration = route.Duration.ValueInSecond
        };
    }
}
