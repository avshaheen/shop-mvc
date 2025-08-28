using DoJoin.Core.Domain.ScheduleTasks;
using DoJoin.Data.Migrations;
using FluentMigrator;

namespace DoJoin.Data.Extend.Migrations.ScheduleTaskTable;

[DoJoinUpdateMigration("2024-08-13 00:00:00", "Schedule task for sync currency with dojoin",UpdateMigrationType.Settings)]
public class DataMigration : Migration
{
    protected readonly IDoJoinDataProvider _dataProvider;

    public DataMigration(IDoJoinDataProvider dataProvider)
    {
        _dataProvider = dataProvider;
    }

    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {

        if (!_dataProvider.GetTable<ScheduleTask>().Any(pr => string.Compare(pr.Name, "Sync Dojoin Currencies", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            var multiFactorAuthenticationPermission = _dataProvider.InsertEntity(
                new ScheduleTask
                {
                    Name = "Sync Dojoin Currencies",
                    Type = "DoJoin.Services.Directory.SyncDojoinCurrenciesTask, DoJoin.Services",
                    Enabled = true,
                    Seconds = 3600

                }
            );


        }

    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}