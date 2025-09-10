using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.UseCases;
public class CheckGeoZoneUseCase : IGeoZoneService
{
    private readonly IGeoZoneRepository _geoZoneRepository;
    public CheckGeoZoneUseCase(IGeoZoneRepository geoZoneRepository)
    {
        _geoZoneRepository = geoZoneRepository;
    }
    public async Task<bool> IsPointInActiveZoneAsync(Coordinate point)
    {
        var activeZones = await _geoZoneRepository.GetActiveZonesAsync();
        foreach (var zone in activeZones)
        {
            if (IsPointInPolygon(point, zone.Polygon))
            {
                return true;
            }
        }
        return false;
    }
    private bool IsPointInPolygon(Coordinate point, List<Coordinate> polygon)
    {
        // Алгоритм Ray-Casting
        int i, j, n = polygon.Count;
        bool inside = false;
        for (i = 0, j = n - 1; i < n; j = i++)
        {
            if (((polygon[i].Latitude > point.Latitude) != (polygon[j].Latitude > point.Latitude)) &&
                (point.Longitude < (polygon[j].Longitude - polygon[i].Longitude) * (point.Latitude - polygon[i].Latitude) /
                 (polygon[j].Latitude - polygon[i].Latitude) + polygon[i].Longitude))
            {
                inside = !inside;
            }
        }
        return inside;
    }
}