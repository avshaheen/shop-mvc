using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Media;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product video mapping entity builder
/// </summary>
public partial class ProductVideoBuilder : DoJoinEntityBuilder<ProductVideo>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ProductVideo.VideoId)).AsInt32().ForeignKey<Video>()
            .WithColumn(nameof(ProductVideo.ProductId)).AsInt32().ForeignKey<Product>();
    }

    #endregion
}