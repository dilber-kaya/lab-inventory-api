using LabInventory.Domain.Enums;

namespace LabInventory.Application.DTOs.Chemicals;

public class HazardClassificationDto
{
    public HazardClass HazardClass { get; set; }
    public string? Severity { get; set; }
    public string? HStatement { get; set; }
}
