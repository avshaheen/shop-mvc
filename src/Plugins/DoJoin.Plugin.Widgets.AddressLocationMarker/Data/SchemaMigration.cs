using FluentMigrator;
using DoJoin.Data.Migrations;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using DoJoin.Data.Extensions;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Data
{
    [DoJoinMigration("2025/06/09 08:40:55:1687541", "Widgets.AddressLocationMarker base schema")]
    public class SchemaMigration : AutoReversingMigration
    {
        protected IMigrationManager _migrationManager;

        public SchemaMigration(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        public override void Up()
        {
            if (!Schema.Table(nameof(MarkerLimitation)).Exists())
                Create.TableFor<MarkerLimitation>();

            if (!Schema.Table(nameof(MarkerLimitationPoints)).Exists())
                Create.TableFor<MarkerLimitationPoints>();
        }
    }
}