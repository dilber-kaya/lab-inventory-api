using System.Reflection;
using LabInventory.Domain.Entities;
using LabInventory.Domain.Enums;
using LabInventory.Domain.ValueObjects;
using LabInventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LabInventory.Tests;

public class EfCoreHazardClassificationTests : IDisposable
{
    private readonly LabInventoryDbContext _context;

    public EfCoreHazardClassificationTests()
    {
        var options = new DbContextOptionsBuilder<LabInventoryDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new LabInventoryDbContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    private static List<HazardClassification> GetBackingField(Chemical chemical)
    {
        var field = typeof(Chemical).GetField("_hazardClassifications",
            BindingFlags.NonPublic | BindingFlags.Instance)!;
        return (List<HazardClassification>)field.GetValue(chemical)!;
    }

    [Fact]
    public async Task SameKey_DifferentSeverity_UpdatesInPlace()
    {
        // Create chemical with (Flammable, "Danger")
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();

        // Load (tracked) and modify
        var loaded = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);

        var backingField = GetBackingField(loaded);
        backingField.Clear();
        backingField.Add(new HazardClassification(HazardClass.Flammable, "Warning"));

        _context.Entry(loaded).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Verify
        var result = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);
        Assert.Single(result.HazardClassifications);
        Assert.Equal("Warning", result.HazardClassifications[0].Severity);
    }

    [Fact]
    public async Task DifferentKey_DeletesOldAddsNew()
    {
        // Create chemical with Flammable
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();

        // Load and replace with Corrosive
        var loaded = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);

        var backingField = GetBackingField(loaded);
        backingField.Clear();
        backingField.Add(new HazardClassification(HazardClass.Corrosive, "Warning"));

        _context.Entry(loaded).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Verify only Corrosive exists
        var result = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);
        Assert.Single(result.HazardClassifications);
        Assert.Equal(HazardClass.Corrosive, result.HazardClassifications[0].HazardClass);
    }

    [Fact]
    public async Task CompleteReplacement_DeletesAllAddsAll()
    {
        // Create chemical with [Flammable, Corrosive]
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Corrosive, "Warning"));
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();

        // Load and replace with [Oxidizing, Irritant]
        var loaded = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);

        var backingField = GetBackingField(loaded);
        backingField.Clear();
        backingField.Add(new HazardClassification(HazardClass.Oxidizing, "Danger"));
        backingField.Add(new HazardClassification(HazardClass.Irritant, "Warning"));

        _context.Entry(loaded).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Verify exactly 2 rows with correct classes
        var result = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);
        Assert.Equal(2, result.HazardClassifications.Count);
        Assert.Contains(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Oxidizing);
        Assert.Contains(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Irritant);
        Assert.DoesNotContain(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Flammable);
        Assert.DoesNotContain(result.HazardClassifications, hc => hc.HazardClass == HazardClass.Corrosive);
    }

    [Fact]
    public async Task UpdatedAt_ChangesWhenOnlyCollectionModified()
    {
        // Create chemical
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();

        var initialUpdatedAt = chemical.UpdatedAt;

        // Small delay so UTC times differ
        Thread.Sleep(10);

        // Load and modify only the collection
        var loaded = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);

        var backingField = GetBackingField(loaded);
        backingField.Clear();
        backingField.Add(new HazardClassification(HazardClass.Corrosive, "Warning"));

        _context.Entry(loaded).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Verify UpdatedAt changed
        Assert.True(loaded.UpdatedAt > initialUpdatedAt);
    }

    [Fact]
    public async Task ScalarUpdate_WithoutCollectionChange_StillWorks()
    {
        // Create chemical with a classification
        var chemical = new Chemical("Test", UnitOfMeasurement.Gram);
        chemical.AddHazardClassification(new HazardClassification(HazardClass.Flammable, "Danger"));
        _context.Chemicals.Add(chemical);
        await _context.SaveChangesAsync();

        // Load and update only scalar properties
        var loaded = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);

        loaded.Update("Updated Name", UnitOfMeasurement.Liter, null, null, null);

        _context.Entry(loaded).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Verify scalar persisted AND existing classifications unchanged
        var result = await _context.Chemicals
            .Include(c => c.HazardClassifications)
            .FirstAsync(c => c.Id == chemical.Id);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal(UnitOfMeasurement.Liter, result.Unit);
        Assert.Single(result.HazardClassifications);
        Assert.Equal(HazardClass.Flammable, result.HazardClassifications[0].HazardClass);
        Assert.Equal("Danger", result.HazardClassifications[0].Severity);
    }
}
