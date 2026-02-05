using Bakheel.Entities;
using Bakheel.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Bakheel.Services;

public class VehicleTypeService : IVehicleTypeService
{
    private readonly AppDbContext _context;

    public VehicleTypeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VehicleTypeEntity>> GetAllAsync()
    {
        return await _context.VehicleTypes.ToListAsync();
    }

    public async Task<VehicleTypeEntity?> GetByIdAsync(int id)
    {
        return await _context.VehicleTypes.FindAsync(id);
    }

    public async Task<VehicleTypeEntity> CreateAsync(VehicleTypeEntity vehicleType)
    {
        _context.VehicleTypes.Add(vehicleType);
        await _context.SaveChangesAsync();
        return vehicleType;
    }

    public async Task UpdateAsync(VehicleTypeEntity vehicleType)
    {
        _context.Entry(vehicleType).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vehicleType = await _context.VehicleTypes.FindAsync(id);
        if (vehicleType != null)
        {
            _context.VehicleTypes.Remove(vehicleType);
            await _context.SaveChangesAsync();
        }
    }
}
