using DoJoin.Core;
using DoJoin.Core.Domain.Localization;

namespace DoJoin.Plugin.Widgets.AllInOne.Domain
{
    public class AllInOneObject : BaseEntity, ILocalizedEntity
    {
        public string CssFileList { get; set; }

        public int DisplayOrder { get; set; }

        public int WidgetTypeId { get; set; }

        public int ManufactureId { get; set; }

        public int VendorId { get; set; }

        public int CategoryId { get; set; }
        public int ItemNumber { get; set; }

        public int PictureId { get; set; }
        public int PictureSize { get; set; }

        public string HtmlCode { get; set; }

        public string JsFileList { get; set; }

        public string Name { get; set; }

        public bool Published { get; set; }

        public string CustomWidgetZone { get; set; }
        public string SystemWidgetZone { get; set; }
        public bool ShowOutOfStockProducts { get; set; }
    }
}