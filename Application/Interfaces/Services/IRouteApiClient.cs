using Domain.Entities;

namespace Application.Interfaces.Services;
public interface IRouteApiClient
{
    Task<Route> GetRouteAsync(Coordinate start, Coordinate end);
}
