using LabInventory.Domain.Entities;
using LabInventory.Domain.Enums;

namespace LabInventory.Tests;

public class ChemicalTests
{
    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var name = "";
        var unit = UnitOfMeasurement.Liter;

        // Act
        var act = () => new Chemical(name, unit);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithNegativeMinimumStockLevel_ThrowsArgumentException()
    {
        // Arrange
        var name = "Ethanol";
        var unit = UnitOfMeasurement.Liter;
        var minimumStockLevel = -1m;

        // Act
        var act = () => new Chemical(name, unit, minimumStockLevel: minimumStockLevel);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithNullMinimumStockLevel_CreatesChemical()
    {
        // Arrange
        var name = "Acetone";
        var unit = UnitOfMeasurement.Milliliter;

        // Act
        var chemical = new Chemical(name, unit);

        // Assert
        Assert.Equal(name, chemical.Name);
        Assert.Null(chemical.MinimumStockLevel);
    }

    [Fact]
    public void Constructor_WithPositiveMinimumStockLevel_CreatesChemical()
    {
        // Arrange
        var name = "Hydrochloric Acid";
        var unit = UnitOfMeasurement.Liter;
        var minimumStockLevel = 5m;

        // Act
        var chemical = new Chemical(name, unit, minimumStockLevel: minimumStockLevel);

        // Assert
        Assert.Equal(minimumStockLevel, chemical.MinimumStockLevel);
    }
}
