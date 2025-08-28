using FluentMigrator;
using DoJoin.Data.Extensions;
using DoJoin.Data.Migrations;
using DoJoin.Plugin.Pickup.PickupInStore.Domain;

namespace DoJoin.Plugin.Pickup.PickupInStore.Data;

[DoJoinMigration("2020/02/03 09:30:17:6455422", "Pickup.PickupInStore base schema", MigrationProcessType.Installation)]
public class SchemaMigration : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<StorePickupPoint>();
    }
}