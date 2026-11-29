using LabInventory.Domain.Common;

namespace LabInventory.Domain.Entities;

public class StorageLocation : IAuditable
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    private StorageLocation() { Name = string.Empty; }

    public StorageLocation(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Storage location name is required.", nameof(name));

        Name = name;
        Description = description;
    }
}
