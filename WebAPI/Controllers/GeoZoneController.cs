using Application.Interfaces.Services;
using Domain.Entities;

using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;
[Route("api/v1/[controller]")]
[ApiController]
public class GeoZoneController : ControllerBase
{
    private readonly IGeoZoneService _geoZoneService;
    public GeoZoneController(IGeoZoneService geoZoneService)
    {
        _geoZoneService = geoZoneService;
    }
    [HttpPost("check")]
    public async Task<IActionResult> CheckPointInZone([FromBody] Coordinate point)
    {
        var isInZone = await _geoZoneService.IsPointInActiveZoneAsync(point);
        return Ok(new { IsInZone = isInZone });
    }
}
