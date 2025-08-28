using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipment item entity builder
/// </summary>
public partial class ShipmentItemBuilder : DoJoinEntityBuilder<ShipmentItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(ShipmentItem.ShipmentId)).AsInt32().ForeignKey<Shipment>();
    }

    #endregion
}