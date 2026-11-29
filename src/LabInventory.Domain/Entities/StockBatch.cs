using LabInventory.Domain.Common;

namespace LabInventory.Domain.Entities;

public class StockBatch : IAuditable
{
    public int Id { get; private set; }
    public int ChemicalId { get; private set; }
    public int SupplierId { get; private set; }
    public int StorageLocationId { get; private set; }
    public string LotNumber { get; private set; }
    public decimal Quantity { get; private set; }
    public DateOnly? ExpiryDate { get; private set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    private StockBatch() { LotNumber = string.Empty; }

    public StockBatch(
        int chemicalId,
        int supplierId,
        int storageLocationId,
        string lotNumber,
        decimal quantity,
        DateOnly? expiryDate = null)
    {
        if (chemicalId <= 0)
            throw new ArgumentException("Chemical ID must be positive.", nameof(chemicalId));

        if (supplierId <= 0)
            throw new ArgumentException("Supplier ID must be positive.", nameof(supplierId));

        if (storageLocationId <= 0)
            throw new ArgumentException("Storage location ID must be positive.", nameof(storageLocationId));

        if (string.IsNullOrWhiteSpace(lotNumber))
            throw new ArgumentException("Lot number is required.", nameof(lotNumber));

        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));

        ChemicalId = chemicalId;
        SupplierId = supplierId;
        StorageLocationId = storageLocationId;
        LotNumber = lotNumber;
        Quantity = quantity;
        ExpiryDate = expiryDate;
    }
}
