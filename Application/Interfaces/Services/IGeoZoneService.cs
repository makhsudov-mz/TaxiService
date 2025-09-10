using Domain.Entities;

namespace Application.Interfaces.Services;
public interface IGeoZoneService
{
    Task<bool> IsPointInActiveZoneAsync(Coordinate point);
}
