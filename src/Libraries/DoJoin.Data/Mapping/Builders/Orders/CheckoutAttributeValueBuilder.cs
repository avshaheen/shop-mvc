using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Orders;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Orders;

/// <summary>
/// Represents a checkout attribute value entity builder
/// </summary>
public partial class CheckoutAttributeValueBuilder : DoJoinEntityBuilder<CheckoutAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CheckoutAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(nameof(CheckoutAttributeValue.ColorSquaresRgb)).AsString(100).Nullable()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(CheckoutAttributeValue), nameof(CheckoutAttributeValue.AttributeId))).AsInt32().ForeignKey<CheckoutAttribute>();
    }

    #endregion
}