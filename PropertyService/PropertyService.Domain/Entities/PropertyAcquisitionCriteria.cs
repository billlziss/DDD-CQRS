using PropertyService.Domain.ValueObjects;

namespace PropertyService.Domain.Entities;

/// <summary>
/// One property type of a property. The type and subtype names are owned by ContentService
/// (AcquisitionCriteriaType and AcquisitionCriteriaSubType).
/// </summary>
public sealed class PropertyAcquisitionCriteria
{
    public int Id { get; private set; }
    public PropertyId PropertyId { get; private set; } = null!;
    public int AcquisitionCriteriaTypeId { get; private set; }
    public int? AcquisitionCriteriaSubTypeId { get; private set; }

    private PropertyAcquisitionCriteria() { } // EF Core

    public static PropertyAcquisitionCriteria Create(PropertyId propertyId, int typeId, int? subTypeId = null) => new()
    {
        PropertyId = propertyId,
        AcquisitionCriteriaTypeId = typeId,
        AcquisitionCriteriaSubTypeId = subTypeId
    };
}
