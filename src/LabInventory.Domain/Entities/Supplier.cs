using LabInventory.Domain.Common;

namespace LabInventory.Domain.Entities;

public class Supplier : IAuditable
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? ContactPerson { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    private Supplier() { Name = string.Empty; }

    public Supplier(
        string name,
        string? contactPerson = null,
        string? email = null,
        string? phone = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Supplier name is required.", nameof(name));

        Name = name;
        ContactPerson = contactPerson;
        Email = email;
        Phone = phone;
    }
}
