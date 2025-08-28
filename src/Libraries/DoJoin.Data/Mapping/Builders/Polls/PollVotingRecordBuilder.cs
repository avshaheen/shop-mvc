using FluentMigrator.Builders.Create.Table;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Polls;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Mapping.Builders.Polls;

/// <summary>
/// Represents a poll voting record entity builder
/// </summary>
public partial class PollVotingRecordBuilder : DoJoinEntityBuilder<PollVotingRecord>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(PollVotingRecord.PollAnswerId)).AsInt32().ForeignKey<PollAnswer>()
            .WithColumn(nameof(PollVotingRecord.CustomerId)).AsInt32().ForeignKey<Customer>();
    }

    #endregion
}