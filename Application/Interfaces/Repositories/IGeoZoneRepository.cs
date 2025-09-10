using Domain.Entities;

namespace Application.Interfaces.Repositories;
public interface IGeoZoneRepository
{
    Task<IEnumerable<GeoZone>> GetActiveZonesAsync();
}
