using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Vendors;

namespace DoJoin.Data.Mapping.Builders.Vendors;

/// <summary>
/// Represents a vendor attribute entity builder
/// </summary>
public partial class VendorAttributeBuilder : DoJoinEntityBuilder<VendorAttribute>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(VendorAttribute.Name)).AsString(400).NotNullable();
    }

    #endregion
}