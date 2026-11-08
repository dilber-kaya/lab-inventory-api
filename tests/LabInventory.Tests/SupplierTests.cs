using LabInventory.Domain.Entities;

namespace LabInventory.Tests;

public class SupplierTests
{
    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var name = " ";

        // Act
        var act = () => new Supplier(name);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithValidName_CreatesSupplier()
    {
        // Arrange
        var name = "Sigma-Aldrich";

        // Act
        var supplier = new Supplier(name);

        // Assert
        Assert.Equal(name, supplier.Name);
    }

    [Fact]
    public void Constructor_WithoutOptionalFields_DefaultsToNull()
    {
        // Arrange
        var name = "Merck";

        // Act
        var supplier = new Supplier(name);

        // Assert
        Assert.Null(supplier.ContactPerson);
        Assert.Null(supplier.Email);
        Assert.Null(supplier.Phone);
    }
}
