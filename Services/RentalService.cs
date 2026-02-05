using Bakheel.Domain.Entities;
using Bakheel.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Bakheel.Services;

public class RentalService : IRentalService
{
    private readonly AppDbContext _context;

    public RentalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RentalEntity>> GetAllAsync()
    {
        return await _context.Rentals.ToListAsync();
    }

    public async Task<RentalEntity?> GetByIdAsync(int id)
    {
        return await _context.Rentals.FindAsync(id);
    }

    public async Task<RentalEntity> CreateAsync(RentalEntity rental)
    {
        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();
        return rental;
    }

    public async Task UpdateAsync(RentalEntity rental)
    {
        _context.Entry(rental).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental != null)
        {
            _context.Rentals.Remove(rental);
            await _context.SaveChangesAsync();
        }
    }
}
