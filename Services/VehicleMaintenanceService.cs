using Bakheel.Entities;
using Bakheel.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Bakheel.Services;

public class VehicleMaintenanceService : IVehicleMaintenanceService
{
    private readonly AppDbContext _context;

    public VehicleMaintenanceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VehicleMaintenanceEntity>> GetAllAsync()
    {
        return await _context.VehicleMaintenances.ToListAsync();
    }

    public async Task<VehicleMaintenanceEntity?> GetByIdAsync(int id)
    {
        return await _context.VehicleMaintenances.FindAsync(id);
    }

    public async Task<VehicleMaintenanceEntity> CreateAsync(VehicleMaintenanceEntity maintenance)
    {
        _context.VehicleMaintenances.Add(maintenance);
        await _context.SaveChangesAsync();
        return maintenance;
    }

    public async Task UpdateAsync(VehicleMaintenanceEntity maintenance)
    {
        _context.Entry(maintenance).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var maintenance = await _context.VehicleMaintenances.FindAsync(id);
        if (maintenance != null)
        {
            _context.VehicleMaintenances.Remove(maintenance);
            await _context.SaveChangesAsync();
        }
    }
}
