using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Orders;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Orders;

/// <summary>
/// Represents a shopping cart item entity builder
/// </summary>
public partial class ShoppingCartItemBuilder : DoJoinEntityBuilder<ShoppingCartItem>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ShoppingCartItem.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(ShoppingCartItem.ProductId)).AsInt32().ForeignKey<Product>();
    }

    #endregion
}