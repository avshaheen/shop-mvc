using FluentMigrator.Builders.Create.Table;
using DoJoin.Data.Mapping.Builders;
using DoJoin.Plugin.Widgets.AddressLocationMarker.Domain;

namespace DoJoin.Plugin.Widgets.AddressLocationMarker.Data
{
    public class MarkerLimitationPointsBuilder : DoJoinEntityBuilder<MarkerLimitationPoints>
    {
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
        .WithColumn(nameof(MarkerLimitationPoints.MarkerLimitationId)).AsInt32()
        .WithColumn(nameof(MarkerLimitationPoints.Latitude)).AsDecimal(18, 15).Nullable()
        .WithColumn(nameof(MarkerLimitationPoints.Longitude)).AsDecimal(18, 15).Nullable();

        }
    }
}