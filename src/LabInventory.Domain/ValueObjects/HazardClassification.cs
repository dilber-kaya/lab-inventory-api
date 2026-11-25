using LabInventory.Domain.Enums;

namespace LabInventory.Domain.ValueObjects;

public class HazardClassification
{
    public HazardClass HazardClass { get; }
    public string? Severity { get; }
    public string? HStatement { get; }

    private HazardClassification() { }

    public HazardClassification(HazardClass hazardClass, string? severity = null, string? hStatement = null)
    {
        HazardClass = hazardClass;
        Severity = severity;
        HStatement = hStatement;
    }
}
