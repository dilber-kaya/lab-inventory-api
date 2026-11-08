using LabInventory.Domain.Entities;

namespace LabInventory.Tests;

public class StockBatchTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidChemicalId_ThrowsArgumentException(int chemicalId)
    {
        // Arrange & Act
        var act = () => new StockBatch(chemicalId, 1, 1, "LOT-001", 10m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidSupplierId_ThrowsArgumentException(int supplierId)
    {
        // Arrange & Act
        var act = () => new StockBatch(1, supplierId, 1, "LOT-001", 10m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidStorageLocationId_ThrowsArgumentException(int storageLocationId)
    {
        // Arrange & Act
        var act = () => new StockBatch(1, 1, storageLocationId, "LOT-001", 10m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithEmptyLotNumber_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => new StockBatch(1, 1, 1, " ", 10m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithNegativeQuantity_ThrowsArgumentException()
    {
        // Arrange & Act
        var act = () => new StockBatch(1, 1, 1, "LOT-001", -1m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithZeroQuantity_CreatesStockBatch()
    {
        // Arrange & Act
        var batch = new StockBatch(1, 1, 1, "LOT-001", 0m);

        // Assert
        Assert.Equal(0m, batch.Quantity);
    }

    [Fact]
    public void Constructor_WithValidValues_CreatesStockBatch()
    {
        // Arrange
        var chemicalId = 1;
        var supplierId = 2;
        var storageLocationId = 3;
        var lotNumber = "LOT-2026-001";
        var quantity = 5.5m;
        var expiryDate = new DateOnly(2027, 6, 15);

        // Act
        var batch = new StockBatch(chemicalId, supplierId, storageLocationId, lotNumber, quantity, expiryDate);

        // Assert
        Assert.Equal(chemicalId, batch.ChemicalId);
        Assert.Equal(supplierId, batch.SupplierId);
        Assert.Equal(storageLocationId, batch.StorageLocationId);
        Assert.Equal(lotNumber, batch.LotNumber);
        Assert.Equal(quantity, batch.Quantity);
        Assert.Equal(expiryDate, batch.ExpiryDate);
    }

    [Fact]
    public void Constructor_WithoutExpiryDate_DefaultsToNull()
    {
        // Arrange & Act
        var batch = new StockBatch(1, 1, 1, "LOT-001", 10m);

        // Assert
        Assert.Null(batch.ExpiryDate);
    }
}
