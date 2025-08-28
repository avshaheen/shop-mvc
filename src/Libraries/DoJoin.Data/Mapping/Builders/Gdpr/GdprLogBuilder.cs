using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Gdpr;

namespace DoJoin.Data.Mapping.Builders.Gdpr;

/// <summary>
/// Represents a GDPR log entity builder
/// </summary>
public partial class GdprLogBuilder : DoJoinEntityBuilder<GdprLog>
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