using LabInventory.Domain.Entities;

namespace LabInventory.Tests;

public class StorageLocationTests
{
    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        // Arrange
        var name = " ";

        // Act
        var act = () => new StorageLocation(name);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_WithValidName_CreatesStorageLocation()
    {
        // Arrange
        var name = "Flammable Cabinet A";

        // Act
        var location = new StorageLocation(name);

        // Assert
        Assert.Equal(name, location.Name);
    }

    [Fact]
    public void Constructor_WithoutDescription_DefaultsToNull()
    {
        // Arrange
        var name = "Cold Storage Room";

        // Act
        var location = new StorageLocation(name);

        // Assert
        Assert.Null(location.Description);
    }
}
