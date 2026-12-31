using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyService.Domain.Entities;
using PropertyService.Domain.ValueObjects;

namespace PropertyService.Infrastructure.EntityConfigurations;

/// <summary>
/// EF Core entity configuration for the PropertyAcquisitionCriteria entity.
/// </summary>
public class PropertyAcquisitionCriteriaEntityConfiguration : IEntityTypeConfiguration<PropertyAcquisitionCriteria>
{
    public void Configure(EntityTypeBuilder<PropertyAcquisitionCriteria> builder)
    {
        builder.ToTable("PropertyAcquisitionCriteria");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PropertyId)
            .HasConversion(id => id.Value, value => PropertyId.From(value))
            .IsRequired();

        builder.HasOne<Property>().WithMany().HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => new { x.PropertyId, x.AcquisitionCriteriaTypeId, x.AcquisitionCriteriaSubTypeId })
            .IsUnique()
            .HasFilter(null);
    }
}
