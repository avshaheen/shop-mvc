using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using DoJoin.Web.Framework.Models;
using System.ComponentModel.DataAnnotations;
using DoJoin.Core.Domain.Customers;
using DoJoin.Web.Framework.Mvc.ModelBinding;

namespace DoJoin.Plugin.Widgets.AllInOne.Models
{
    public partial record AllInOneModel : BaseDoJoinEntityModel, ILocalizedModel<AllInOnLocalizedModel>
    {
        public AllInOneModel()
        {
            AvailableSystemWidgetZones = new List<SelectListItem>();
            AvailableWidgetTypes = new List<SelectListItem>();
            AvailableCategories = new List<SelectListItem>();
            AvailableManufacturers = new List<SelectListItem>();
            AvailableVendors = new List<SelectListItem>();
            Locales = new List<AllInOnLocalizedModel>();

        }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.cssFileList")]
        public string CssFileList { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.HtmlCode")]
        public string HtmlCode { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.jsFileList")]
        public string JsFileList { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.Name")]
        public string Name { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.Published")]
        public bool Published { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.SystemWidgetZone")]
        public string SystemWidgetZone { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.CustomWidgetZone")]
        public string CustomWidgetZone { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.WidgetTypeId")]
        public int WidgetTypeId { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.CategoryId")]
        public int CategoryId { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.ManufactureId")]
        public int ManufactureId { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.VendorId")]
        public int VendorId { get; set; }

        [UIHint("Picture")]
        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.Picture")]
        public int PictureId { get; set; }     
        
        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.PictureSize")]
        public int PictureSize { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.ItemNumber")]
        public int ItemNumber { get; set; }


        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.ShowOutOfStockProducts")]
        public bool ShowOutOfStockProducts { get; set; }

        public IList<AllInOnLocalizedModel> Locales { get; set; }

        public IList<SelectListItem> AvailableSystemWidgetZones { get; set; }
        public IList<SelectListItem> AvailableWidgetTypes { get; set; }
        public IList<SelectListItem> AvailableManufacturers { get; set; }
        public IList<SelectListItem> AvailableCategories { get; set; }
        public IList<SelectListItem> AvailableVendors { get; set; }

    }
    public partial record AllInOnLocalizedModel : ILocalizedLocaleModel
    {
        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.Name")]
        public string Name { get; set; }

        [DoJoinResourceDisplayName("Plugins.Widgets.AllInOne.Fields.HtmlCode")]
        public string HtmlCode { get; set; }

        public int LanguageId { get; set; }
    }

}
