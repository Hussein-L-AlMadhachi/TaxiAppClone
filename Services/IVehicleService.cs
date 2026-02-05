using Bakheel.Entities;

namespace Bakheel.Services;

public interface IVehicleService
{
    Task<IEnumerable<VehicleEntity>> GetAllAsync();
    Task<VehicleEntity?> GetByIdAsync(int id); // BaseEntity uses int Id
    Task<VehicleEntity> CreateAsync(VehicleEntity vehicle);
    Task UpdateAsync(VehicleEntity vehicle);
    Task DeleteAsync(int id);
}
