using LabInventory.Domain.Enums;

namespace LabInventory.Application.DTOs.Chemicals;

public class UpdateChemicalRequest
{
    public string Name { get; set; } = string.Empty;
    public string? CasNumber { get; set; }
    public string? MolecularFormula { get; set; }
    public UnitOfMeasurement Unit { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public List<HazardClassificationDto>? HazardClassifications { get; set; }
}
