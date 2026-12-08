using LabInventory.Application.DTOs.Chemicals;
using LabInventory.Application.Interfaces.Repositories;
using LabInventory.Application.Interfaces.Services;
using LabInventory.Domain.Entities;
using LabInventory.Domain.ValueObjects;

namespace LabInventory.Application.Services;

public class ChemicalService : IChemicalService
{
    private readonly IChemicalRepository _chemicalRepository;

    public ChemicalService(IChemicalRepository chemicalRepository)
    {
        _chemicalRepository = chemicalRepository;
    }

    public async Task<ChemicalResponse> CreateAsync(CreateChemicalRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var chemical = new Chemical(
            request.Name,
            request.Unit,
            request.CasNumber,
            request.MolecularFormula,
            request.MinimumStockLevel);

        if (request.HazardClassifications is not null)
        {
            foreach (var dto in request.HazardClassifications)
            {
                chemical.AddHazardClassification(
                    new HazardClassification(dto.HazardClass, dto.Severity, dto.HStatement));
            }
        }

        var created = await _chemicalRepository.AddAsync(chemical);

        return MapToResponse(created);
    }

    public async Task<ChemicalResponse?> GetByIdAsync(int id)
    {
        var chemical = await _chemicalRepository.GetByIdAsync(id);

        if (chemical is null)
            return null;

        return MapToResponse(chemical);
    }

    public async Task<IEnumerable<ChemicalResponse>> GetAllAsync()
    {
        var chemicals = await _chemicalRepository.GetAllAsync();

        return chemicals.Select(MapToResponse);
    }

    public async Task<ChemicalResponse> UpdateAsync(int id, UpdateChemicalRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var chemical = await _chemicalRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Chemical with ID {id} was not found.");

        chemical.Update(
            request.Name,
            request.Unit,
            request.CasNumber,
            request.MolecularFormula,
            request.MinimumStockLevel);

        if (request.HazardClassifications is not null)
        {
            if (request.HazardClassifications.Count == 0)
                throw new ArgumentException("Hazard classifications list cannot be empty. Omit the field to keep existing classifications.");

            var classifications = request.HazardClassifications
                .Select(dto => new HazardClassification(dto.HazardClass, dto.Severity, dto.HStatement))
                .ToList();

            chemical.SetHazardClassifications(classifications);
        }

        await _chemicalRepository.UpdateAsync(chemical);

        return MapToResponse(chemical);
    }

    public async Task DeactivateAsync(int id)
    {
        var chemical = await _chemicalRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Chemical with ID {id} was not found.");

        chemical.Deactivate();

        await _chemicalRepository.UpdateAsync(chemical);
    }

    public async Task ReactivateAsync(int id)
    {
        var chemical = await _chemicalRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Chemical with ID {id} was not found.");

        chemical.Reactivate();

        await _chemicalRepository.UpdateAsync(chemical);
    }

    public async Task DeleteAsync(int id)
    {
        var chemical = await _chemicalRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Chemical with ID {id} was not found.");

        if (chemical.IsActive)
            throw new InvalidOperationException("Cannot delete an active chemical. Deactivate it first.");

        var hasStockBatches = await _chemicalRepository.HasStockBatchesAsync(id);

        if (hasStockBatches)
            throw new InvalidOperationException("Cannot delete chemical that has associated stock batches.");

        await _chemicalRepository.DeleteAsync(chemical);
    }

    private static ChemicalResponse MapToResponse(Chemical chemical)
    {
        return new ChemicalResponse
        {
            Id = chemical.Id,
            Name = chemical.Name,
            CasNumber = chemical.CasNumber,
            MolecularFormula = chemical.MolecularFormula,
            Unit = chemical.Unit,
            MinimumStockLevel = chemical.MinimumStockLevel,
            IsActive = chemical.IsActive,
            CreatedAt = chemical.CreatedAt,
            UpdatedAt = chemical.UpdatedAt,
            HazardClassifications = chemical.HazardClassifications
                .Select(hc => new HazardClassificationDto
                {
                    HazardClass = hc.HazardClass,
                    Severity = hc.Severity,
                    HStatement = hc.HStatement
                })
                .ToList()
        };
    }
}
