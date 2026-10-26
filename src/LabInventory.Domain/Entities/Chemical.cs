using LabInventory.Domain.Enums;
using LabInventory.Domain.ValueObjects;

namespace LabInventory.Domain.Entities;

public class Chemical
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? CasNumber { get; private set; }
    public string? MolecularFormula { get; private set; }
    public UnitOfMeasurement Unit { get; private set; }
    public decimal? MinimumStockLevel { get; private set; }

    private readonly List<HazardClassification> _hazardClassifications = new();
    public IReadOnlyList<HazardClassification> HazardClassifications => _hazardClassifications.AsReadOnly();

    private Chemical() { Name = string.Empty; }

    public Chemical(
        string name,
        UnitOfMeasurement unit,
        string? casNumber = null,
        string? molecularFormula = null,
        decimal? minimumStockLevel = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Chemical name is required.", nameof(name));

        if (minimumStockLevel.HasValue && minimumStockLevel.Value < 0)
            throw new ArgumentException("Minimum stock level cannot be negative.", nameof(minimumStockLevel));

        Name = name;
        Unit = unit;
        CasNumber = casNumber;
        MolecularFormula = molecularFormula;
        MinimumStockLevel = minimumStockLevel;
    }

    public void AddHazardClassification(HazardClassification classification)
    {
        ArgumentNullException.ThrowIfNull(classification);
        _hazardClassifications.Add(classification);
    }
}
