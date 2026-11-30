using LabInventory.Domain.Entities;
using LabInventory.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabInventory.Infrastructure.Data.Configurations;

public class ChemicalConfiguration : IEntityTypeConfiguration<Chemical>
{
    public void Configure(EntityTypeBuilder<Chemical> builder)
    {
        // Table
        builder.ToTable("Chemicals");

        // Primary key
        builder.HasKey(c => c.Id);

        // Properties
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.CasNumber)
            .HasMaxLength(20);

        builder.Property(c => c.MolecularFormula)
            .HasMaxLength(100);

        builder.Property(c => c.Unit)
            .IsRequired();

        builder.Property(c => c.MinimumStockLevel)
            .HasPrecision(18, 4);

        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .IsRequired();

        // Owned collection: HazardClassifications
        builder.OwnsMany<HazardClassification>("HazardClassifications", hc =>
        {
            hc.ToTable("ChemicalHazardClassifications");
            hc.HasKey("ChemicalId", "HazardClass");

            hc.WithOwner().HasForeignKey("ChemicalId");

            hc.Property(h => h.HazardClass)
                .IsRequired();

            hc.Property(h => h.Severity)
                .HasMaxLength(50);

            hc.Property(h => h.HStatement)
                .HasMaxLength(20);
        });

        // Tell EF Core to use the private backing field for the collection
        builder.Navigation("HazardClassifications")
            .HasField("_hazardClassifications");
    }
}
