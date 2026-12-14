using LabInventory.Domain.Entities;
using LabInventory.Domain.Enums;
using LabInventory.Domain.ValueObjects;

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

    [Fact]
    public void AddHazardClassification_WithValidClassification_AddsToCollection()
    {
        // Arrange
        var chemical = new Chemical("Sulfuric Acid", UnitOfMeasurement.Liter);
        var classification = new HazardClassification(HazardClass.Corrosive, "Category 1", "H314");

        // Act
        chemical.AddHazardClassification(classification);

        // Assert
        Assert.Single(chemical.HazardClassifications);
        Assert.Equal(HazardClass.Corrosive, chemical.HazardClassifications[0].HazardClass);
    }

    [Fact]
    public void AddHazardClassification_WithNull_ThrowsArgumentNullException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Act
        var act = () => chemical.AddHazardClassification(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void AddHazardClassification_WithDuplicateHazardClass_ThrowsArgumentException()
    {
        var chemical = new Chemical("Test Chemical", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));

        Assert.Throws<ArgumentException>(() =>
            chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Warning")));
    }

    [Fact]
    public void NewChemical_IsActiveByDefault()
    {
        // Arrange & Act
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Assert
        Assert.True(chemical.IsActive);
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Act
        chemical.Deactivate();

        // Assert
        Assert.False(chemical.IsActive);
    }

    [Fact]
    public void Deactivate_WhenAlreadyInactive_ThrowsInvalidOperationException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);
        chemical.Deactivate();

        // Act
        var act = () => chemical.Deactivate();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Reactivate_SetsIsActiveToTrue()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);
        chemical.Deactivate();

        // Act
        chemical.Reactivate();

        // Assert
        Assert.True(chemical.IsActive);
    }

    [Fact]
    public void Reactivate_WhenAlreadyActive_ThrowsInvalidOperationException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Act
        var act = () => chemical.Reactivate();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Update_ValidData_UpdatesProperties()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter, casNumber: "64-17-5");

        // Act
        chemical.Update(
            name: "Methanol",
            unit: UnitOfMeasurement.Gram,
            casNumber: "67-56-1",
            molecularFormula: "CH3OH",
            minimumStockLevel: 10m);

        // Assert
        Assert.Equal("Methanol", chemical.Name);
        Assert.Equal(UnitOfMeasurement.Gram, chemical.Unit);
        Assert.Equal("67-56-1", chemical.CasNumber);
        Assert.Equal("CH3OH", chemical.MolecularFormula);
        Assert.Equal(10m, chemical.MinimumStockLevel);
    }

    [Fact]
    public void Update_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Act
        var act = () => chemical.Update("", UnitOfMeasurement.Gram, null, null, null);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Update_NegativeMinimumStockLevel_ThrowsArgumentException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        // Act
        var act = () => chemical.Update("Ethanol", UnitOfMeasurement.Liter, null, null, -1m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void SetHazardClassifications_WithValidCollection_ReplacesExisting()
    {
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));

        var newClassifications = new List<HazardClassification>
        {
            new(HazardClass.Corrosive, "Warning"),
            new(HazardClass.Oxidizing)
        };

        chemical.SetHazardClassifications(newClassifications);

        Assert.Equal(2, chemical.HazardClassifications.Count);
        Assert.Contains(chemical.HazardClassifications, hc => hc.HazardClass == HazardClass.Corrosive);
        Assert.Contains(chemical.HazardClassifications, hc => hc.HazardClass == HazardClass.Oxidizing);
        Assert.DoesNotContain(chemical.HazardClassifications, hc => hc.HazardClass == HazardClass.Flammable);
    }

    [Fact]
    public void SetHazardClassifications_WithNull_ThrowsArgumentNullException()
    {
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);

        Assert.Throws<ArgumentNullException>(() => chemical.SetHazardClassifications(null!));
    }

    [Fact]
    public void SetHazardClassifications_WithEmptyCollection_ThrowsArgumentException()
    {
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);

        Assert.Throws<ArgumentException>(() =>
            chemical.SetHazardClassifications(new List<HazardClassification>()));
    }

    [Fact]
    public void SetHazardClassifications_WithDuplicateHazardClass_ThrowsArgumentException()
    {
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);

        var duplicates = new List<HazardClassification>
        {
            new(HazardClass.Flammable, "Danger"),
            new(HazardClass.Flammable, "Warning")
        };

        Assert.Throws<ArgumentException>(() => chemical.SetHazardClassifications(duplicates));
    }

    [Fact]
    public void SetHazardClassifications_WithSingleItem_ReplacesExisting()
    {
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable));
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Corrosive));

        chemical.SetHazardClassifications(new List<HazardClassification>
        {
            new(HazardClass.Oxidizing, "Warning")
        });

        Assert.Single(chemical.HazardClassifications);
        Assert.Equal(HazardClass.Oxidizing, chemical.HazardClassifications[0].HazardClass);
    }
}
