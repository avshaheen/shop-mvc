using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Shipping;

namespace DoJoin.Data.Mapping.Builders.Shipping;

/// <summary>
/// Represents a delivery date entity builder
/// </summary>
public partial class DeliveryDateBuilder : DoJoinEntityBuilder<DeliveryDate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(DeliveryDate.Name)).AsString(400).NotNullable();
    }

    #endregion
}