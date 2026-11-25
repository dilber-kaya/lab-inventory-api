using LabInventory.Domain.Entities;

namespace LabInventory.Application.Interfaces.Repositories;

public interface IChemicalRepository
{
    Task<Chemical?> GetByIdAsync(int id);
    Task<IEnumerable<Chemical>> GetAllAsync();
    Task<Chemical> AddAsync(Chemical chemical);
    Task UpdateAsync(Chemical chemical);
    Task DeleteAsync(Chemical chemical);
    Task<bool> HasStockBatchesAsync(int chemicalId);
}
