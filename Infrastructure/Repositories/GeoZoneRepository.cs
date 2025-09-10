using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;
public class GeoZoneRepository : IGeoZoneRepository
{
    private readonly ApplicationDbContext _context;
    public GeoZoneRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<GeoZone>> GetActiveZonesAsync()
    {
        return await _context.GeoZones.Where(z => z.IsActive).ToListAsync();
    }
}
