using Domain.Entities;

namespace Application.Interfaces.Repositories;
public interface IDriverRepository
{
    Task<IEnumerable<Driver>> GetAllAsync();
}
