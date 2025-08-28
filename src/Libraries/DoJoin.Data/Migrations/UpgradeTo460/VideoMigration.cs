using FluentMigrator;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Media;
using DoJoin.Data.Extensions;
using DoJoin.Data.Mapping;

namespace DoJoin.Data.Migrations.UpgradeTo460;

[DoJoinSchemaMigration("2022-03-16 00:00:00", "Product video")]
public class VideoMigration : ForwardOnlyMigration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        if (!Schema.Table(NameCompatibilityManager.GetTableName(typeof(Video))).Exists())
            Create.TableFor<Video>();

        if (!Schema.Table(NameCompatibilityManager.GetTableName(typeof(ProductVideo))).Exists())
            Create.TableFor<ProductVideo>();
    }
}