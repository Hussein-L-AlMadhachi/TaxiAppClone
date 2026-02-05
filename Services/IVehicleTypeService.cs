using Bakheel.Entities;

namespace Bakheel.Services;

public interface IVehicleTypeService
{
    Task<IEnumerable<VehicleTypeEntity>> GetAllAsync();
    Task<VehicleTypeEntity?> GetByIdAsync(int id);
    Task<VehicleTypeEntity> CreateAsync(VehicleTypeEntity vehicleType);
    Task UpdateAsync(VehicleTypeEntity vehicleType);
    Task DeleteAsync(int id);
}
