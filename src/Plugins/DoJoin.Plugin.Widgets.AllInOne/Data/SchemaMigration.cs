using FluentMigrator;
using DoJoin.Data.Migrations;
using DoJoin.Plugin.Widgets.AllInOne.Domain;
using DoJoin.Data.Extensions;

namespace DoJoin.Plugin.Widgets.AllInOne.Data
{
    [DoJoinMigration("2025/05/17 08:40:55:1687541", "Install the Widgets.AllInOne base schema")]
    public class SchemaMigration : ForwardOnlyMigration
    {
        protected IMigrationManager _migrationManager;
        public SchemaMigration(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        public override void Up()
        {
            if (!Schema.Table(nameof(AllInOneObject)).Exists())
                Create.TableFor<AllInOneObject>();
        }
    }
}