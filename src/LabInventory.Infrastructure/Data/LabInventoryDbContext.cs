using LabInventory.Domain.Common;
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

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.UpdatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
