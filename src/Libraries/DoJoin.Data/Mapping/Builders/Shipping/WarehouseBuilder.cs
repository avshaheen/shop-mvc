using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Shipping;

namespace DoJoin.Data.Mapping.Builders.Shipping;

/// <summary>
/// Represents a warehouse entity builder
/// </summary>
public partial class WarehouseBuilder : DoJoinEntityBuilder<Warehouse>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(Warehouse.Name)).AsString(400).NotNullable();
    }

    #endregion
}