using Application.Interfaces.Repositories;
using Domain.Entities;

using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data;
public class DriverRepository : IDriverRepository
{
    private readonly ApplicationDbContext _context;
    public DriverRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Driver>> GetAllAsync()
    {
        return await _context.Drivers.ToListAsync();
    }
}