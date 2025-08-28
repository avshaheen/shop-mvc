using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Vendors;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor attribute value entity builder
/// </summary>
public partial class VendorAttributeValueBuilder : DoJoinEntityBuilder<VendorAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(VendorAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(VendorAttributeValue), nameof(VendorAttributeValue.AttributeId))).AsInt32().ForeignKey<VendorAttribute>();
    }

    #endregion
}