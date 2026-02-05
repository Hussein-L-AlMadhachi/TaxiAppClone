using Bakheel.Entities;

namespace Bakheel.Services;

public interface IVehicleMaintenanceService
{
    Task<IEnumerable<VehicleMaintenanceEntity>> GetAllAsync();
    Task<VehicleMaintenanceEntity?> GetByIdAsync(int id);
    Task<VehicleMaintenanceEntity> CreateAsync(VehicleMaintenanceEntity maintenance);
    Task UpdateAsync(VehicleMaintenanceEntity maintenance);
    Task DeleteAsync(int id);
}
