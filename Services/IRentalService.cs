using Bakheel.Domain.Entities;

namespace Bakheel.Services;

public interface IRentalService
{
    Task<IEnumerable<RentalEntity>> GetAllAsync();
    Task<RentalEntity?> GetByIdAsync(int id);
    Task<RentalEntity> CreateAsync(RentalEntity rental);
    Task UpdateAsync(RentalEntity rental);
    Task DeleteAsync(int id);
}
