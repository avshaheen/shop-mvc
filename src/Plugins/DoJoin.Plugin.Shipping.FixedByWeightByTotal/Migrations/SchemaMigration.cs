using FluentMigrator;
using DoJoin.Data.Extensions;
using DoJoin.Data.Migrations;
using DoJoin.Plugin.Shipping.FixedByWeightByTotal.Domain;

namespace DoJoin.Plugin.Shipping.FixedByWeightByTotal.Data;

[DoJoinMigration("2020/02/03 08:40:55:1687541", "Shipping.FixedByWeightByTotal base schema", MigrationProcessType.Installation)]
public class SchemaMigration : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<ShippingByWeightByTotalRecord>();
    }
}