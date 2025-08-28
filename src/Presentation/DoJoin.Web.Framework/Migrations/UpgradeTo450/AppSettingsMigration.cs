using FluentMigrator;
using DoJoin.Core.Configuration;
using DoJoin.Core.Infrastructure;
using DoJoin.Data.Migrations;
using DoJoin.Web.Framework.WebOptimizer;

namespace DoJoin.Web.Framework.Migrations.UpgradeTo450;

[DoJoinMigration("2021-10-07 00:00:00", "Pseudo-migration to update appSettings.json file", MigrationProcessType.Update)]
public class AppSettingsMigration : MigrationBase
{
    public override void Up()
    {
        var fileProvider = EngineContext.Current.Resolve<IDoJoinFileProvider>();

        var rootDir = fileProvider.MapPath("~/");

        var config = new WebOptimizerConfig
        {
            EnableTagHelperBundling = false,
            EnableCaching = true,
            EnableDiskCache = true,
            AllowEmptyBundle = true,
            CacheDirectory = fileProvider.Combine(rootDir, @"wwwroot\bundles")
        };

        AppSettingsHelper.SaveAppSettings(new List<IConfig> { config }, fileProvider);
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}