using Application.UseCases;

using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;
[Route("api/v1/[controller]")]
[ApiController]
public class TripHistoryController : ControllerBase
{
    private readonly GetTripHistoryUseCase _tripHistoryUseCase;
    public TripHistoryController(GetTripHistoryUseCase tripHistoryUseCase)
    {
        _tripHistoryUseCase = tripHistoryUseCase;
    }
    [HttpGet("{tripId}")]
    public async Task<IActionResult> GetTripRoute(Guid tripId)
    {
        var result = await _tripHistoryUseCase.ExecuteAsync(tripId);
        return Ok(result);
    }
}