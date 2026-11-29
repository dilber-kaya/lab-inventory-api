using LabInventory.Domain.Enums;

namespace LabInventory.Application.DTOs.Chemicals;

public class ChemicalResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CasNumber { get; set; }
    public string? MolecularFormula { get; set; }
    public UnitOfMeasurement Unit { get; set; }
    public decimal? MinimumStockLevel { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<HazardClassificationDto> HazardClassifications { get; set; } = new();
}
