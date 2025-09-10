using Domain.Entities;

namespace Application.Interfaces.Repositories;
public interface ITripRepository
{
    Task<Trip> GetByIdAsync(Guid tripId);
}
