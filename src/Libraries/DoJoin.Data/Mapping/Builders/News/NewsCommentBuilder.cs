using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.News;
using DoJoin.Core.Domain.Stores;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.News;

/// <summary>
/// Represents a news comment entity builder
/// </summary>
public partial class NewsCommentBuilder : DoJoinEntityBuilder<NewsComment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(NewsComment.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(NewsComment.NewsItemId)).AsInt32().ForeignKey<NewsItem>()
            .WithColumn(nameof(NewsComment.StoreId)).AsInt32().ForeignKey<Store>();
    }

    #endregion
}