using Application.DTOs.Requests;
using Application.DTOs.Responses;

namespace Application.Interfaces.Services;
public interface IDriverOptimizationService
{
    Task<DriverOptimizationResponseDto> FindNearestDriverAsync(DriverOptimizationRequestDto request);
}
