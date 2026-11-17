using LabInventory.Application.DTOs.Chemicals;

namespace LabInventory.Application.Interfaces.Services;

public interface IChemicalService
{
    Task<ChemicalResponse> CreateAsync(CreateChemicalRequest request);
    Task<ChemicalResponse?> GetByIdAsync(int id);
    Task<IEnumerable<ChemicalResponse>> GetAllAsync();
    Task<ChemicalResponse> UpdateAsync(int id, UpdateChemicalRequest request);
    Task DeactivateAsync(int id);
    Task ReactivateAsync(int id);
    Task DeleteAsync(int id);
}
