using System.Data;
using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Affiliates;
using DoJoin.Core.Domain.Common;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Affiliates;

/// <summary>
/// Represents a affiliate entity builder
/// </summary>
public partial class AffiliateBuilder : DoJoinEntityBuilder<Affiliate>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Affiliate.AddressId)).AsInt32().ForeignKey<Address>().OnDelete(Rule.None);
    }

    #endregion
}