using System.Data;
using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Forums;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Forums;

/// <summary>
/// Represents a forum topic entity builder
/// </summary>
public partial class ForumTopicBuilder : DoJoinEntityBuilder<ForumTopic>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ForumTopic.Subject)).AsString(450).NotNullable()
            .WithColumn(nameof(ForumTopic.CustomerId)).AsInt32().ForeignKey<Customer>(onDelete: Rule.None)
            .WithColumn(nameof(ForumTopic.ForumId)).AsInt32().ForeignKey<Forum>();
    }

    #endregion
}