using FluentMigrator;
using Microsoft.AspNetCore.Http.Features;
using DoJoin.Core.Configuration;
using DoJoin.Core.Infrastructure;
using DoJoin.Data;
using DoJoin.Data.Migrations;
using DoJoin.Web.Framework.WebOptimizer;

namespace DoJoin.Web.Framework.Migrations.UpgradeTo470;

[DoJoinMigration("2023-11-17 00:00:00", "Pseudo-migration to update appSettings.json file", MigrationProcessType.Update)]
public class AppSettingsMigration : MigrationBase
{

    public override void Up()
    {
        var fileProvider = EngineContext.Current.Resolve<IDoJoinFileProvider>();

        var dataConfig = DataSettingsManager.LoadSettings();
        dataConfig.WithNoLock = false;

        var rootDir = fileProvider.MapPath("~/");
        var woConfig = new WebOptimizerConfig
        {
            CdnUrl = string.Empty,
            HttpsCompression = HttpsCompressionMode.Compress,
            EnableTagHelperBundling = false,
            EnableCaching = true,
            EnableDiskCache = true,
            AllowEmptyBundle = true,
            CacheDirectory = fileProvider.Combine(rootDir, @"wwwroot\bundles")
        };


        AppSettingsHelper.SaveAppSettings(new List<IConfig> { dataConfig, woConfig }, fileProvider);
    }

    public override void Down() { }
}