using Application.DTOs.Requests;
using Application.Interfaces.Services;

using Microsoft.AspNetCore.Mvc;
namespace WebAPI.Controllers;
[Route("api/v1/[controller]")]
[ApiController]
public class DriverController : ControllerBase
{
    private readonly IDriverOptimizationService _optimizationService;
    public DriverController(IDriverOptimizationService optimizationService)
    {
        _optimizationService = optimizationService;
    }
    [HttpPost("optimize")]
    public async Task<IActionResult> OptimizeDriver([FromBody] DriverOptimizationRequestDto request)
    {
        var result = await _optimizationService.FindNearestDriverAsync(request);
        return Ok(result);
    }
}
