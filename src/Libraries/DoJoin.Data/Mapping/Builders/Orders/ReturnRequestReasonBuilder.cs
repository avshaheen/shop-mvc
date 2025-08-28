using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Orders;

namespace DoJoin.Data.Mapping.Builders.Orders;

/// <summary>
/// Represents a return request reason entity builder
/// </summary>
public partial class ReturnRequestReasonBuilder : DoJoinEntityBuilder<ReturnRequestReason>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table.WithColumn(nameof(ReturnRequestReason.Name)).AsString(400).NotNullable();
    }

    #endregion
}