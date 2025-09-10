using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

using Domain.Entities;

namespace Application.UseCases;
public class OptimizeDriverPositionUseCase : IDriverOptimizationService
{
    private readonly IRouteApiClient _routeApiClient;
    private readonly IDriverRepository _driverRepository;
    public OptimizeDriverPositionUseCase(IRouteApiClient routeApiClient, IDriverRepository driverRepository)
    {
        _routeApiClient = routeApiClient;
        _driverRepository = driverRepository;
    }
    public async Task<DriverOptimizationResponseDto> FindNearestDriverAsync(DriverOptimizationRequestDto request)
    {
        var drivers = await _driverRepository.GetAllAsync();
        Driver nearestDriver = null;
        double minDuration = double.MaxValue;

        foreach (var driver in drivers)
        {
            var route = await _routeApiClient.GetRouteAsync(driver.Location, request.CallPoint);
            if (route.Duration.ValueInSecond < minDuration)
            {
                minDuration = route.Duration.ValueInSecond;
                nearestDriver = driver;
            }
        }

        return new DriverOptimizationResponseDto
        {
            DriverId = nearestDriver.Id,
            ETA = minDuration
        };
    }
}