using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Catalog;

namespace DoJoin.Data.Mapping.Builders.Catalog;

/// <summary>
/// Represents a related product entity builder
/// </summary>
public partial class RelatedProductBuilder : DoJoinEntityBuilder<RelatedProduct>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
    }

    #endregion
}