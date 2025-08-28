using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Seo;

namespace DoJoin.Data.Mapping.Builders.Seo;

/// <summary>
/// Represents a url record entity builder
/// </summary>
public partial class UrlRecordBuilder : DoJoinEntityBuilder<UrlRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(UrlRecord.EntityName)).AsString(400).NotNullable()
            .WithColumn(nameof(UrlRecord.Slug)).AsString(400).NotNullable();
    }

    #endregion
}