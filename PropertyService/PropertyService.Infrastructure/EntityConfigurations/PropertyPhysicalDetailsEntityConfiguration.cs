using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyPhysicalDetails entity.
/// A property can have several rows, one per building.
/// </summary>
public class PropertyPhysicalDetailsEntityConfiguration : IEntityTypeConfiguration<PropertyPhysicalDetails>
{
    public void Configure(EntityTypeBuilder<PropertyPhysicalDetails> builder)
    {
        builder.ToTable("PropertyPhysicalDetails");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(
                id => id.Value,
                value => value == 0 ? PropertyPhysicalDetailsId.Create() : PropertyPhysicalDetailsId.From(value))
            .ValueGeneratedOnAdd()
            .Metadata.SetBeforeSaveBehavior(PropertySaveBehavior.Ignore);

        builder.Property(x => x.PropertyId)
            .HasConversion(id => id.Value, value => PropertyId.From(value))
            .IsRequired();
        builder.Property(x => x.PropertyAddressId)
            .HasConversion(id => id!.Value, value => PropertyAddressId.From(value));

        builder.HasOne<Property>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<PropertyAddress>().WithMany().HasForeignKey(x => x.PropertyAddressId).OnDelete(DeleteBehavior.NoAction);

        builder.Property(x => x.SqFeet).HasColumnType("decimal(18,2)");
        builder.Property(x => x.LotSize).HasColumnType("decimal(18,4)");
        builder.Property(x => x.AvailableSpace).HasColumnType("decimal(18,2)");
        builder.Property(x => x.LoadFactorPercent).HasColumnType("decimal(18,4)");
        builder.Property(x => x.OperatingExpensesPerSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.OfficePercentage).HasColumnType("decimal(18,4)");
        builder.Property(x => x.OutdoorStorageSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.FloorLoadingPSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.InlineSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvgRentMo).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TwelveMonthLeaseExp).HasColumnType("decimal(18,2)");
        builder.Property(x => x.DevelopableAcres).HasColumnType("decimal(18,4)");
        builder.Property(x => x.PueRatio).HasColumnType("decimal(18,4)");
        builder.Property(x => x.PowerCapacityMw).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailablePowerMw).HasColumnType("decimal(18,2)");
        builder.Property(x => x.GrossLeasableArea).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailableGLA).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalUnits).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailableUnits).HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalAcres).HasColumnType("decimal(18,4)");
        builder.Property(x => x.BuildingSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailableBuildingSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.WhiteSpaceSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailableWhiteSpaceSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.StageSF).HasColumnType("decimal(18,2)");
        builder.Property(x => x.AvailableStageSF).HasColumnType("decimal(18,2)");

        builder.Property(x => x.Building).HasMaxLength(100);
        builder.Property(x => x.Stories).HasMaxLength(100);
        builder.Property(x => x.FloorPlates).HasMaxLength(100);
        builder.Property(x => x.Elevators).HasMaxLength(100);
        builder.Property(x => x.ParkingRatio).HasMaxLength(100);
        builder.Property(x => x.ZoningType).HasMaxLength(100);
        builder.Property(x => x.APN).HasMaxLength(100);
        builder.Property(x => x.ClearHeightMinMax).HasMaxLength(100);
        builder.Property(x => x.ColumnSpacingFt).HasMaxLength(100);
        builder.Property(x => x.PowerSupply).HasMaxLength(100);
        builder.Property(x => x.CoTenancyClauses).HasMaxLength(500);
        builder.Property(x => x.AccessFrontage).HasMaxLength(500);
        builder.Property(x => x.HighestBestUse).HasMaxLength(500);
        builder.Property(x => x.LotDimensions).HasMaxLength(100);
        builder.Property(x => x.FbOutlets).HasMaxLength(500);

        builder.Property(x => x.CreatedAt).HasColumnName("CreatedDate");
        builder.Property(x => x.UpdatedAt).HasColumnName("ModifiedDate");
    }
}
