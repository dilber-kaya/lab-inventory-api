using LabInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabInventory.Infrastructure.Data;

public class LabInventoryDbContext : DbContext
{
    public DbSet<Chemical> Chemicals => Set<Chemical>();
    public DbSet<StockBatch> StockBatches => Set<StockBatch>();

    public LabInventoryDbContext(DbContextOptions<LabInventoryDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LabInventoryDbContext).Assembly);
    }
}
