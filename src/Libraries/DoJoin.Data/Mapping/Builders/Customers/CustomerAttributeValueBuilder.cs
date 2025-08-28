using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Customers;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Customers;

/// <summary>
/// Represents a customer attribute value entity builder
/// </summary>
public partial class CustomerAttributeValueBuilder : DoJoinEntityBuilder<CustomerAttributeValue>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CustomerAttributeValue.Name)).AsString(400).NotNullable()
            .WithColumn(NameCompatibilityManager.GetColumnName(typeof(CustomerAttributeValue), nameof(CustomerAttributeValue.AttributeId))).AsInt32().ForeignKey<CustomerAttribute>();
    }

    #endregion
}