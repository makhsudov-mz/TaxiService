using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;
public class TripRepository : ITripRepository
{
    private readonly ApplicationDbContext _context;
    public TripRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Trip> GetByIdAsync(Guid tripId)
    {
        return await _context.Trips.FindAsync(tripId);
    }
}
