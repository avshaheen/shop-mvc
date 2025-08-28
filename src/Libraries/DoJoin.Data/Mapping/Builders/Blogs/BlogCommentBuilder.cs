using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Blogs;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Stores;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Blogs;

/// <summary>
/// Represents a blog comment entity builder
/// </summary>
public partial class BlogCommentBuilder : DoJoinEntityBuilder<BlogComment>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(BlogComment.StoreId)).AsInt32().ForeignKey<Store>()
            .WithColumn(nameof(BlogComment.CustomerId)).AsInt32().ForeignKey<Customer>()
            .WithColumn(nameof(BlogComment.BlogPostId)).AsInt32().ForeignKey<BlogPost>();
    }

    #endregion
}