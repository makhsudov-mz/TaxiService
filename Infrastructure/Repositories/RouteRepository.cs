using Application.Interfaces.Repositories;

using Domain.Entities;

using Infrastructure.Data;

namespace Infrastructure.Repositories;
public class RouteRepository : IRouteRepository
{
    private readonly ApplicationDbContext _context;

    public RouteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(Route route)
    {
        await _context.Routes.AddAsync(route);
        await _context.SaveChangesAsync();
    }

    public async Task<Route> GetByIdAsync(Guid routeId) => 
        await _context.Routes.FindAsync(routeId);
}
