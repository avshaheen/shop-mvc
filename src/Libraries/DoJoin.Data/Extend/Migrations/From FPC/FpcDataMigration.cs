using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Common;
using DoJoin.Data.Mapping;
using DoJoin.Data.Migrations;
using FluentMigrator;
namespace Fpc.Data.Extened.Migrations.FromFPC
{
    [DoJoinMigration("2025-05-30 14:28:00", "FromFPC 4.40.0", UpdateMigrationType.Data)]
    public class FpcDataMigration : Migration
    {
        public override void Up()
        {
            var ProductTableName = NameCompatibilityManager.GetTableName(typeof(Product));

            if (!Schema.Table(ProductTableName).Column(nameof(Product.ReservedQuantity)).Exists())
            {
                Alter.Table(ProductTableName)
                    .AddColumn(nameof(Product.ReservedQuantity)).AsInt32().SetExistingRowsTo(0);
            }

            if (!Schema.Table(ProductTableName).Column(nameof(Product.SpecialPrice)).Exists())
            {
                Alter.Table(ProductTableName)
                    .AddColumn(nameof(Product.SpecialPrice)).AsDecimal().Nullable().SetExistingRowsTo(null);
            }

            if (!Schema.Table(ProductTableName).Column(nameof(Product.SpecialPriceStartDateTimeUtc)).Exists())
            {
                Alter.Table(ProductTableName)
                    .AddColumn(nameof(Product.SpecialPriceStartDateTimeUtc)).AsDateTime().Nullable().SetExistingRowsTo(null);
            }

            if (!Schema.Table(ProductTableName).Column(nameof(Product.SpecialPriceEndDateTimeUtc)).Exists())
            {
                Alter.Table(ProductTableName)
                    .AddColumn(nameof(Product.SpecialPriceEndDateTimeUtc)).AsDateTime().Nullable().SetExistingRowsTo(null);
            }

            //add addtional columns to Product Warehouse Inventory
            var WProductWarehouseInventoryTableName = NameCompatibilityManager.GetTableName(typeof(ProductWarehouseInventory));
            //add column
            if (!Schema.Table(WProductWarehouseInventoryTableName).Column(nameof(ProductWarehouseInventory.ProductAttributeCombinationId)).Exists())
            {
                Alter.Table(WProductWarehouseInventoryTableName)
                    .AddColumn(nameof(ProductWarehouseInventory.ProductAttributeCombinationId)).AsInt32().Nullable().SetExistingRowsTo(null);
            }

            //add addtional columns to Product Warehouse Inventory
            var ProductAttributeCombinationTable = NameCompatibilityManager.GetTableName(typeof(ProductAttributeCombination));
            //add column
            if (!Schema.Table(ProductAttributeCombinationTable).Column(nameof(ProductAttributeCombination.ReservedQuantity)).Exists())
            {
                Alter.Table(ProductAttributeCombinationTable)
                    .AddColumn(nameof(ProductAttributeCombination.ReservedQuantity)).AsInt32().SetExistingRowsTo(0);
            }

            var AddressTableName = NameCompatibilityManager.GetTableName(typeof(Address));

            if (!Schema.Table(AddressTableName).Column(nameof(Address.Latitude)).Exists())
            {
                Alter.Table(AddressTableName)
                    .AddColumn(nameof(Address.Latitude)).AsDecimal(18, 15).Nullable();
            }

            if (!Schema.Table(AddressTableName).Column(nameof(Address.Longitude)).Exists())
            {
                Alter.Table(AddressTableName)
                    .AddColumn(nameof(Address.Longitude)).AsDecimal(18, 15).Nullable();
            }

        }
        public override void Down()
        {
            //add the downgrade logic if necessary 
        }
    }
}
