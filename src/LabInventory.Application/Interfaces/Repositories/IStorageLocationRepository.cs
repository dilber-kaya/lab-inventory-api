using LabInventory.Domain.Entities;

namespace LabInventory.Application.Interfaces.Repositories;

public interface IStorageLocationRepository
{
    Task<StorageLocation?> GetByIdAsync(int id);
    Task<IEnumerable<StorageLocation>> GetAllAsync();
    Task<StorageLocation> AddAsync(StorageLocation storageLocation);
    Task DeleteAsync(StorageLocation storageLocation);
}
