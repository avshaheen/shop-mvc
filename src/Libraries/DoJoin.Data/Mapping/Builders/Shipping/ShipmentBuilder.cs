using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Orders;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Shipping;

/// <summary>
/// Represents a shipment entity builder
/// </summary>
public partial class ShipmentBuilder : DoJoinEntityBuilder<Shipment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(Shipment.OrderId)).AsInt32().ForeignKey<Order>();
    }

    #endregion
}