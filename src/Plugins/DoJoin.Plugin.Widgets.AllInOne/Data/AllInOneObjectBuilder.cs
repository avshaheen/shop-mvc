using FluentMigrator.Builders.Create.Table;
using DoJoin.Data.Mapping.Builders;
using DoJoin.Plugin.Widgets.AllInOne.Domain;

namespace DoJoin.Plugin.Widgets.AllInOne.Data
{
    public class AllInOneObjectBuilder : DoJoinEntityBuilder<AllInOneObject>
    {
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(AllInOneObject.Name)).AsString(400)
                .WithColumn(nameof(AllInOneObject.HtmlCode)).AsString().Nullable()
                .WithColumn(nameof(AllInOneObject.SystemWidgetZone)).AsString(100);
        }
    }
}