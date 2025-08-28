using DoJoin.Core.Domain.Configuration;
using DoJoin.Data.Migrations;
using FluentMigrator;

namespace DoJoin.Data.Extend.Migrations.SettingTable;

[DoJoinUpdateMigration("2024-07-13 16:40:04", "set commonsetting for tag helper caching",UpdateMigrationType.Settings)]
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

        if (!_dataProvider.GetTable<Setting>().Any(pr => string.Compare(pr.Name, "commonsettings.taghelpercacheexpiresaftermins", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            _dataProvider.InsertEntity(
                  new Setting
                  {
                      Name = "commonsettings.taghelpercacheexpiresaftermins",
                      Value = "720",
                      StoreId = 0
                  }
              );


        }
        if (!_dataProvider.GetTable<Setting>().Any(pr => string.Compare(pr.Name, "commonsettings.tagHelpercachingenabled", StringComparison.InvariantCultureIgnoreCase) == 0))
        {
            _dataProvider.InsertEntity(
                  new Setting
                  {
                      Name = "commonsettings.tagHelpercachingenabled",
                      Value = "false",
                      StoreId = 0
                  }
              );


        }

    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}