using LabInventory.Domain.Entities;

namespace LabInventory.Application.Interfaces.Repositories;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(int id);
    Task<IEnumerable<Supplier>> GetAllAsync();
    Task<Supplier> AddAsync(Supplier supplier);
    Task DeleteAsync(Supplier supplier);
}
