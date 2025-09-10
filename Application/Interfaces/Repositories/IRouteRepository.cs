using Domain.Entities;

namespace Application.Interfaces.Repositories;
public interface IRouteRepository
{
    Task SaveAsync(Route route);
    Task<Route> GetByIdAsync(Guid routeId);
}
