using LabInventory.Domain.Entities;

namespace LabInventory.Application.Interfaces.Repositories;

public interface IStockBatchRepository
{
    Task<StockBatch?> GetByIdAsync(int id);
    Task<IEnumerable<StockBatch>> GetAllAsync();
    Task<StockBatch> AddAsync(StockBatch stockBatch);
    Task<bool> ExistsByChemicalIdAsync(int chemicalId);
    Task DeleteAsync(StockBatch stockBatch);
}
