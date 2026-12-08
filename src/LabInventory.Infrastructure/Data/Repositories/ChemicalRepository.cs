using LabInventory.Application.Interfaces.Repositories;
using LabInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabInventory.Infrastructure.Data.Repositories;

public class ChemicalRepository : IChemicalRepository
{
    private readonly LabInventoryDbContext _context;

    public ChemicalRepository(LabInventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Chemical?> GetByIdAsync(int id)
    {
        return await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Chemical>> GetAllAsync()
    {
        return await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .ToListAsync();
    }

    public async Task<Chemical> AddAsync(Chemical chemical)
    {
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();
        return chemical;
    }

    public async Task UpdateAsync(Chemical chemical)
    {
        _context.Entry(chemical).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Chemical chemical)
    {
        _context.Chemicals.Remove(chemical);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasStockBatchesAsync(int chemicalId)
    {
        return await _context.StockBatches.AnyAsync(sb => sb.ChemicalId == chemicalId);
    }
}
