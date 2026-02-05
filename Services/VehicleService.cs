using Bakheel.Entities;
using Bakheel.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Bakheel.Services;

public class VehicleService : IVehicleService
{
    private readonly AppDbContext _context;

    public VehicleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VehicleEntity>> GetAllAsync()
    {
        // Only get non-deleted vehicles
        return await _context.Vehicles.Where(v => !v.IsDeleted).ToListAsync();
    }

    public async Task<VehicleEntity?> GetByIdAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle != null && vehicle.IsDeleted)
        {
            return null;
        }
        return vehicle;
    }

    public async Task<VehicleEntity> CreateAsync(VehicleEntity vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task UpdateAsync(VehicleEntity vehicle)
    {
        _context.Entry(vehicle).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle != null)
        {
            vehicle.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
