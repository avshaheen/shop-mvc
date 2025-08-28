using FluentMigrator;
using DoJoin.Core.Domain.Localization;
using DoJoin.Data;
using DoJoin.Data.Mapping;
using DoJoin.Data.Migrations;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;
using System.Linq;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Data.Migrations
{
    [DoJoinMigration("2025-08-26 23:29:00", "add OrderShipping to DoJoin.Plugin.Widgets.AddressLocationMarker")]
    public class OrderShippingMigration : Migration
    {
        private readonly IDoJoinDataProvider _dataProvider;

        public OrderShippingMigration(IDoJoinDataProvider dataProvider)
        {
            _dataProvider = dataProvider;
        }

        public override void Up()
        {

            var markerLimitationName = NameCompatibilityManager.GetTableName(typeof(MarkerLimitation));

            if (!Schema.Table(markerLimitationName).Column(nameof(MarkerLimitation.OrderShippingExclTaxValue)).Exists())
            {
                Alter.Table(markerLimitationName)
                    .AddColumn(nameof(MarkerLimitation.OrderShippingExclTaxValue)).AsDecimal().SetExistingRowsTo(0);
            }

            if (!Schema.Table(markerLimitationName).Column(nameof(MarkerLimitation.OrderShippingInclTaxValue)).Exists())
            {
                Alter.Table(markerLimitationName)
                    .AddColumn(nameof(MarkerLimitation.OrderShippingInclTaxValue)).AsDecimal().SetExistingRowsTo(0);
            }

            if (!Schema.Table(markerLimitationName).Column(nameof(MarkerLimitation.ShippingMethodId)).Exists())
            {
                Alter.Table(markerLimitationName)
                    .AddColumn(nameof(MarkerLimitation.ShippingMethodId)).AsInt32().SetExistingRowsTo(0);
            }


        }
        public override void Down()
        {
            //add the downgrade logic if necessary 
        }
    }
}
