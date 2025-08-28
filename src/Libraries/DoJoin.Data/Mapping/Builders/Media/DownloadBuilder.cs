using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Media;

namespace DoJoin.Data.Mapping.Builders.Media;

/// <summary>
/// Represents a download entity builder
/// </summary>
public partial class DownloadBuilder : DoJoinEntityBuilder<Download>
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