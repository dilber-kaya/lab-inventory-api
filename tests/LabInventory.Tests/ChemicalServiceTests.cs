using LabInventory.Application.DTOs.Chemicals;
using LabInventory.Application.Interfaces.Repositories;
using LabInventory.Application.Services;
using LabInventory.Domain.Entities;
using LabInventory.Domain.Enums;
using LabInventory.Domain.ValueObjects;
using Moq;

namespace LabInventory.Tests;

public class ChemicalServiceTests
{
    private readonly Mock<IChemicalRepository> _chemicalRepositoryMock;
    private readonly ChemicalService _service;

    public ChemicalServiceTests()
    {
        _chemicalRepositoryMock = new Mock<IChemicalRepository>();
        _service = new ChemicalService(_chemicalRepositoryMock.Object);
    }

    // --- CreateAsync ---

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsChemicalResponse()
    {
        // Arrange
        var request = new CreateChemicalRequest
        {
            Name = "Ethanol",
            CasNumber = "64-17-5",
            MolecularFormula = "C2H5OH",
            Unit = UnitOfMeasurement.Liter,
            MinimumStockLevel = 5m
        };

        _chemicalRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Chemical>()))
            .ReturnsAsync((Chemical c) => c);

        // Act
        var response = await _service.CreateAsync(request);

        // Assert
        Assert.Equal("Ethanol", response.Name);
        Assert.Equal("64-17-5", response.CasNumber);
        Assert.Equal("C2H5OH", response.MolecularFormula);
        Assert.Equal(UnitOfMeasurement.Liter, response.Unit);
        Assert.Equal(5m, response.MinimumStockLevel);
        Assert.True(response.IsActive);
    }

    [Fact]
    public async Task CreateAsync_WithHazardClassifications_AddsClassifications()
    {
        // Arrange
        var request = new CreateChemicalRequest
        {
            Name = "Sulfuric Acid",
            Unit = UnitOfMeasurement.Liter,
            HazardClassifications = new List<HazardClassificationDto>
            {
                new HazardClassificationDto
                {
                    HazardClass = HazardClass.Corrosive,
                    Severity = "Category 1",
                    HStatement = "H314"
                },
                new HazardClassificationDto
                {
                    HazardClass = HazardClass.AcuteToxicity,
                    Severity = "Category 4",
                    HStatement = "H302"
                }
            }
        };

        _chemicalRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Chemical>()))
            .ReturnsAsync((Chemical c) => c);

        // Act
        var response = await _service.CreateAsync(request);

        // Assert
        Assert.Equal(2, response.HazardClassifications.Count);
        Assert.Equal(HazardClass.Corrosive, response.HazardClassifications[0].HazardClass);
        Assert.Equal("Category 1", response.HazardClassifications[0].Severity);
        Assert.Equal("H314", response.HazardClassifications[0].HStatement);
        Assert.Equal(HazardClass.AcuteToxicity, response.HazardClassifications[1].HazardClass);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateHazardClassifications_ThrowsArgumentException()
    {
        var request = new CreateChemicalRequest
        {
            Name = "Test Chemical",
            Unit = UnitOfMeasurement.Gram,
            HazardClassifications = new List<HazardClassificationDto>
            {
                new() { HazardClass = HazardClass.Flammable, Severity = "Danger" },
                new() { HazardClass = HazardClass.Flammable, Severity = "Warning" }
            }
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.CreateAsync(null!));
    }

    // --- GetByIdAsync ---

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsChemicalResponse()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter, "64-17-5", "C2H5OH", 5m);

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        // Act
        var response = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("Ethanol", response.Name);
        Assert.Equal("64-17-5", response.CasNumber);
        Assert.Equal("C2H5OH", response.MolecularFormula);
        Assert.Equal(UnitOfMeasurement.Liter, response.Unit);
        Assert.Equal(5m, response.MinimumStockLevel);
        Assert.True(response.IsActive);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Chemical?)null);

        // Act
        var response = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(response);
    }

    // --- GetAllAsync ---

    [Fact]
    public async Task GetAllAsync_ReturnsAllChemicals()
    {
        // Arrange
        var chemicals = new List<Chemical>
        {
            new Chemical("Ethanol", UnitOfMeasurement.Liter),
            new Chemical("Acetone", UnitOfMeasurement.Milliliter)
        };

        _chemicalRepositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(chemicals);

        // Act
        var response = (await _service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, response.Count);
        Assert.Equal("Ethanol", response[0].Name);
        Assert.Equal("Acetone", response[1].Name);
    }

    // --- UpdateAsync ---

    [Fact]
    public async Task UpdateAsync_ExistingId_UpdatesAndReturnsResponse()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        var request = new UpdateChemicalRequest
        {
            Name = "Methanol",
            Unit = UnitOfMeasurement.Gram,
            CasNumber = "67-56-1",
            MolecularFormula = "CH3OH",
            MinimumStockLevel = 10m
        };

        // Act
        var response = await _service.UpdateAsync(1, request);

        // Assert
        Assert.Equal("Methanol", response.Name);
        Assert.Equal(UnitOfMeasurement.Gram, response.Unit);
        Assert.Equal("67-56-1", response.CasNumber);
        Assert.Equal("CH3OH", response.MolecularFormula);
        Assert.Equal(10m, response.MinimumStockLevel);
        _chemicalRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Chemical>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Chemical?)null);

        var request = new UpdateChemicalRequest
        {
            Name = "Methanol",
            Unit = UnitOfMeasurement.Gram
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(999, request));
    }

    [Fact]
    public async Task UpdateAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.UpdateAsync(1, null!));
    }

    // --- DeactivateAsync ---

    [Fact]
    public async Task DeactivateAsync_ExistingActiveChemical_Deactivates()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        // Act
        await _service.DeactivateAsync(1);

        // Assert
        Assert.False(chemical.IsActive);
        _chemicalRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Chemical>()), Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Chemical?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeactivateAsync(999));
    }

    // --- ReactivateAsync ---

    [Fact]
    public async Task ReactivateAsync_ExistingInactiveChemical_Reactivates()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);
        chemical.Deactivate();

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        // Act
        await _service.ReactivateAsync(1);

        // Assert
        Assert.True(chemical.IsActive);
        _chemicalRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Chemical>()), Times.Once);
    }

    [Fact]
    public async Task ReactivateAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Chemical?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ReactivateAsync(999));
    }

    // --- DeleteAsync ---

    [Fact]
    public async Task DeleteAsync_InactiveChemicalWithNoBatches_Deletes()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);
        chemical.Deactivate();

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        _chemicalRepositoryMock
            .Setup(r => r.HasStockBatchesAsync(1))
            .ReturnsAsync(false);

        // Act
        await _service.DeleteAsync(1);

        // Assert
        _chemicalRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Chemical>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingId_ThrowsKeyNotFoundException()
    {
        // Arrange
        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Chemical?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(999));
    }

    [Fact]
    public async Task DeleteAsync_ActiveChemical_ThrowsInvalidOperationException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(1));
        _chemicalRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Chemical>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_InactiveChemicalWithBatches_ThrowsInvalidOperationException()
    {
        // Arrange
        var chemical = new Chemical("Ethanol", UnitOfMeasurement.Liter);
        chemical.Deactivate();

        _chemicalRepositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(chemical);

        _chemicalRepositoryMock
            .Setup(r => r.HasStockBatchesAsync(1))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(1));
        _chemicalRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Chemical>()), Times.Never);
    }

    // --- UpdateAsync: HazardClassifications ---

    [Fact]
    public async Task UpdateAsync_WithNullHazardClassifications_PreservesExisting()
    {
        // Arrange: chemical has one classification, request has null HazardClassifications
        var chemical = new Chemical("Test Chemical", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));

        _chemicalRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(chemical);

        var request = new UpdateChemicalRequest
        {
            Name = "Updated Chemical",
            Unit = UnitOfMeasurement.Gram,
            HazardClassifications = null  // null = don't change
        };

        // Act
        var result = await _service.UpdateAsync(1, request);

        // Assert: classification should still be there
        Assert.Single(result.HazardClassifications);
        Assert.Equal(HazardClass.Flammable, result.HazardClassifications[0].HazardClass);
    }

    [Fact]
    public async Task UpdateAsync_WithEmptyHazardClassifications_ThrowsArgumentException()
    {
        // Arrange
        var chemical = new Chemical("Test Chemical", UnitOfMeasurement.Gram);
        _chemicalRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(chemical);

        var request = new UpdateChemicalRequest
        {
            Name = "Updated Chemical",
            Unit = UnitOfMeasurement.Gram,
            HazardClassifications = new List<HazardClassificationDto>()  // empty = error
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(1, request));
    }

    [Fact]
    public async Task UpdateAsync_WithValidHazardClassifications_ReplacesCollection()
    {
        // Arrange: chemical has Flammable, request sends Corrosive + Oxidizing
        var chemical = new Chemical("Test Chemical", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));

        _chemicalRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(chemical);

        var request = new UpdateChemicalRequest
        {
            Name = "Updated Chemical",
            Unit = UnitOfMeasurement.Gram,
            HazardClassifications = new List<HazardClassificationDto>
            {
                new() { HazardClass = HazardClass.Corrosive, Severity = "Warning" },
                new() { HazardClass = HazardClass.Oxidizing }
            }
        };

        // Act
        var result = await _service.UpdateAsync(1, request);

        // Assert: should have new classifications, not old ones
        Assert.Equal(2, result.HazardClassifications.Count);
        Assert.Contains(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Corrosive);
        Assert.Contains(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Oxidizing);
        Assert.DoesNotContain(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Flammable);
    }
}
