using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Core.Domain.Orders;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Discounts;

/// <summary>
/// Represents a discount usage history entity builder
/// </summary>
public partial class DiscountUsageHistoryBuilder : DoJoinEntityBuilder<DiscountUsageHistory>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DiscountUsageHistory.DiscountId)).AsInt32().ForeignKey<Discount>()
            .WithColumn(nameof(DiscountUsageHistory.OrderId)).AsInt32().ForeignKey<Order>();
    }

    #endregion
}