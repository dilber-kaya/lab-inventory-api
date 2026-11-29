using LabInventory.Domain.Common;
using LabInventory.Domain.Enums;
using LabInventory.Domain.ValueObjects;

namespace LabInventory.Domain.Entities;

public class Chemical : IAuditable
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? CasNumber { get; private set; }
    public string? MolecularFormula { get; private set; }
    public UnitOfMeasurement Unit { get; private set; }
    public decimal? MinimumStockLevel { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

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

    public void Update(
        string name,
        UnitOfMeasurement unit,
        string? casNumber,
        string? molecularFormula,
        decimal? minimumStockLevel)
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

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("Chemical is already inactive.");

        IsActive = false;
    }

    public void Reactivate()
    {
        if (IsActive)
            throw new InvalidOperationException("Chemical is already active.");

        IsActive = true;
    }

    public void AddHazardClassification(HazardClassification classification)
    {
        ArgumentNullException.ThrowIfNull(classification);
        _hazardClassifications.Add(classification);
    }
}
